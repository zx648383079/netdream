using Microsoft.EntityFrameworkCore;
using NetDream.Modules.Note.Entities;
using NetDream.Modules.Note.Forms;
using NetDream.Modules.Note.Models;
using NetDream.Shared.Interfaces;
using NetDream.Shared.Models;
using NetDream.Shared.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

namespace NetDream.Modules.Note.Repositories
{
    public class NoteRepository(NoteContext db, 
        IClientContext client, IUserRepository userStore,
        IIdentityRepository identity,
        ILocalizeRepository localize)
    {
        internal const int SYSTEM_TOPIC_MAX = 3;

        public const int STATUS_VISIBLE = 1;
        public const int STATUS_HIDE = 0;

        public IPage<NoteListItem> AdvancedList(NoteQueryForm form)
        {
            var items = db.Notes.Search(form.Keywords, "content")
                .When(form.User > 0, i => i.UserId == form.User)
                .OrderByDescending(i => i.Id)
                .ToPage(form, i => i.SelectAs());
            userStore.Include(items.Items);
            return items;
        }
        public IPage<NoteListItem> GetList(NoteQueryForm form)
        {
            var notice = localize.Language == localize.Default ? 2 : 1;
            var query = db.Notes.Search(form.Keywords, "content")
                .When(form.Id > 0, i => i.Id == form.Id)
                .When(form.Notice > 0, i => i.TopicId == notice)
                .When(form.User > 0, i => i.UserId == form.User);
            if (client.UserId > 0)
            {
                query = query.Where(i => i.Status == STATUS_VISIBLE || i.UserId == client.UserId);
            } else
            {
                query = query.Where(i => i.Status == STATUS_VISIBLE);
            }
            var items = query.OrderByDescending(i => i.Id).ToPage(form, i => i.SelectAs());
            foreach (var item in items.Items)
            {
                item.Html = RenderHtml(item.Html);
            }
            userStore.Include(items.Items);
            Include(items.Items);
            return items;
        }

        private void Include(IEnumerable<NoteListItem> items)
        {
            var idItems = items.Select(item => item.TopicId).Where(i => i > 0)
                .Distinct().ToArray();
            if (idItems.Length == 0)
            {
                return;
            }
            var data = db.Topics.Where(i => idItems.Contains(i.Id))
                .Select(i => new ListArticleItem(i.Id, i.Title)).ToDictionary(i => i.Id);
            if (data.Count == 0)
            {
                return;
            }
            foreach (var item in items)
            {
                if (item.TopicId > 0 && data.TryGetValue(item.TopicId, out var next))
                {
                    item.Topic = next;
                }
            }
        }

        public NoteModel? Get(int id)
        {
            var model = db.Notes.Where(i => i.Id == id).Single()?.CopyTo<NoteModel>();
            if (model is null)
            {
                return null;
            }
            model.User = userStore.Get(model.UserId);
            return model;
        }

        public NoteModel? GetSelf(int id)
        {
            var model = db.Notes.Where(i => i.Id == id && i.UserId == client.UserId).Single()?.CopyTo<NoteModel>();
            if (model is not null)
            {
                model.User = userStore.Get(model.UserId);
            }
            return model;
        }

        public IOperationResult<NoteEntity> Save(NoteForm data, int userId = 0)
        {
            var model = data.Id > 0 ? db.Notes.Where(i => i.Id == data.Id).Single() : 
                new NoteEntity();
            if (data.Id > 0 && userId > 0 && model.UserId != userId)
            {
                return OperationResult.Fail<NoteEntity>("note error");
            }
            model.Content = data.Content;
            model.TopicId = data.TopicId;
            model.ExtraRule = data.ExtraRule;
            model.Properties = data.Properties;
            if (userId > 0 || model.UserId == 0)
            {
                model.UserId = userId;
            }
            if (data.Id == 0 && userId == 0)
            {
                model.UserId = client.UserId;
            }
            if (model.TopicId > 0 && model.TopicId <= SYSTEM_TOPIC_MAX)
            {
                if (!identity.IsRole(client.UserId, "administrator"))
                {
                    return OperationResult.Fail<NoteEntity>("无权限");
                }
            }
            else if (userId > 0 && model.TopicId > 0 
                && !db.Topics.Where(i => i.Id == model.TopicId && i.UserId == userId)
                .Any())
            {
                return OperationResult.Fail<NoteEntity>("无权限");
            }
            var macth = Regex.Match(data.Content, @"^#(\S+?)#\s");
            if (data.Id == 0 && model.TopicId < 1 
                && macth.Success)
            {
                model.TopicId = db.Topics.Where(i => i.UserId == userId && i.Title == macth.Groups[1].Value.Trim())
                    .Value(i => i.Id);
                if (model.TopicId < 1)
                {
                    var topic = new TopicEntity
                    {
                        Title = macth.Groups[1].Value.Trim(),
                        UserId = userId
                    };
                    db.Topics.Save(topic, client.Now);
                    db.SaveChanges();
                    model.TopicId = topic.Id;
                }
                model.Content = data.Content[macth.Value.Length..].Trim();
            }
            db.Notes.Save(model, client.Now);
            db.SaveChanges();
            return OperationResult.Ok(model);
        }

        public IOperationResult<NoteEntity> SelfSave(NoteForm data)
        {
            return Save(data, client.UserId);
        }

        public void Remove(int id)
        {
            db.Notes.Where(i => i.Id == id).ExecuteDelete();
            db.SaveChanges();
        }

        public void SelfRemove(int id)
        {
            db.Notes.Where(i => i.Id == id && i.UserId == client.UserId).ExecuteDelete();
            db.SaveChanges();
        }


        public IPage<TopicListItem> TopicList(TopicQueryForm form)
        {
            var items = db.Topics.Search(form.Keywords, "title")
                .When(form.User > 0, i => i.UserId == form.User)
                .OrderByDescending(i => i.Id)
                .ToPage(form, i => i.SelectAs());
            userStore.Include(items.Items);
            return items;
        }

        public IOperationResult<TopicModel> TopicGet(int id)
        {
            var model = db.Topics.Where(i => i.Id == id).SingleOrDefault()?.CopyTo<TopicModel>();
            if (model is null)
            {
                return OperationResult<TopicModel>.Fail("id is error");
            }
            if (id > SYSTEM_TOPIC_MAX && model.UserId != client.UserId && model.Status != STATUS_VISIBLE)
            {
                return OperationResult<TopicModel>.Fail("topic is private");
            }
            userStore.Include(model);
            model.IsEditable = client.UserId > 0 && (model.UserId == client.UserId || identity.IsRole(model.UserId, "administrator"));
            model.Data = db.Notes.Where(i => i.TopicId == id)
                .OrderByDescending(i => i.Id)
                .SelectAs()
                .ToArray();
            userStore.Include(model.Data);
            return OperationResult.Ok(model);
        }

        public IOperationResult<TopicEntity> TopicSave(TopicForm data)
        {
            var model = data.Id > 0 ? db.Topics.Where(i => i.Id == data.Id).Single() :
                new TopicEntity();
            if (model.Id > SYSTEM_TOPIC_MAX && model.UserId != client.UserId)
            {
                return OperationResult<TopicEntity>.Fail("note error");
            }
            if (model.Id == 0 || model.Id > SYSTEM_TOPIC_MAX)
            {
                model.Title = data.Title;
                model.Description = data.Description;
            }
            model.UserId = client.UserId;
            db.Topics.Save(model, client.Now);
            db.SaveChanges();
            return OperationResult.Ok(model);
        }

        public IOperationResult TopicRemove(int id, bool isManage = false)
        {
            if (id <= SYSTEM_TOPIC_MAX)
            {
                return OperationResult.Fail("无权限删除");
            }
            var model = db.Topics.Where(i => i.Id == id).FirstOrDefault();
            if (model is null || (!isManage && model.UserId != client.UserId))
            {
                return OperationResult.Fail("无权限删除");
            }
            db.Topics.Remove(model);
            db.Notes.Where(i => i.TopicId == id).ExecuteDelete();
            db.SaveChanges();
            return OperationResult.Ok();
        }

        public IOperationResult TopicBatchSave(TopicBatchForm data)
        {
            var model = db.Topics.Where(i => i.Id == data.Id).FirstOrDefault();
            if (model is null || (model.UserId != client.UserId && !identity.IsRole(client.UserId, "administrator")))
            {
                return OperationResult.Fail("无权限修改");
            }
            if (!string.IsNullOrEmpty(data.Title))
            {
                model.Title = data.Title;
                model.Description = data.Description;
                db.Topics.Save(model, client.Now);
            }
            if (!data.Items.Any())
            {
                db.SaveChanges();
                return OperationResult.Ok();
            }
            foreach (var item in data.Items)
            {
                if (item.Id <= 0)
                {
                    continue;
                }
                db.Notes.Where(i => i.TopicId == model.Id && i.Id == item.Id)
                    .ExecuteUpdate(setters => setters.SetProperty(i => i.Properties, item.Properties));
            }
            db.SaveChanges();
            return OperationResult.Ok();
        }


        public string[] Suggestion(string keywords)
        {
            return db.Notes.Search(keywords, "content")
                .Take(4).Select(i => i.Content).ToArray();
        }

        public NoteModel[] GetNewList(int limit = 5)
        {
            var notice = localize.Language == localize.Default ? 2 : 1;
            var items = db.Notes.Where(i => i.TopicId == notice)
                .OrderByDescending(i => i.Id).Take(limit > 0 ? limit : 5)
                .ToArray().Select(i => i.CopyTo<NoteModel>()).ToArray();
            userStore.Include(items);
            return items;
        }

        public IOperationResult<NoteEntity> Change(int id, IDictionary<string, string> data)
        {
            var res = db.Notes.BatchToggle(id, data, "is_notice");
            if (res is null)
            {
                return OperationResult.Fail<NoteEntity>("数据错误");
            }
            db.SaveChanges();
            return OperationResult.Ok(res);
        }

        internal static string RenderHtml(string content)
        {
            var res = HttpUtility.HtmlEncode(content).Replace("\t", "&nbsp;&nbsp;&nbsp;&nbsp;")
                .Replace(" ", "&nbsp;");
            return string.Join("", res.Split('\n').Where(i => !string.IsNullOrWhiteSpace(i))
                .Select(i => $"<p>{i}</p>"));
        }

    }
}
