using Data;
using Entity;
using Microsoft.EntityFrameworkCore;
using Services.Interfaces;
using Services.ServiceModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Services
{
    public class BookmarkService : IBookmarkService
    {
        private ReadLaterDataContext _ReadLaterDataContext;
        private ICategoryService _iCategoryService;

        public BookmarkService(ReadLaterDataContext readLaterDataContext, ICategoryService iCategoryService)
        {
            _ReadLaterDataContext = readLaterDataContext;
            _iCategoryService = iCategoryService;
        }

        public Bookmark CreateBookmark(BookmarkVM bookmark)
        {
            var entityBookmark = new Bookmark();
            var bookmarkId = _iCategoryService.GetCategory(bookmark.Category.Name);

            if (bookmarkId != null)
            {
                entityBookmark.CategoryId = bookmarkId.ID;
            }

            if (bookmark.URL != null)
            {
                entityBookmark.URL = bookmark.URL;
            }

            if (bookmark.ShortDescription != null)
            {
                entityBookmark.ShortDescription = bookmark.ShortDescription;
            }
            entityBookmark.UserID = bookmark.UserID;
            entityBookmark.CreateDate = DateTime.UtcNow;

            if (entityBookmark.URL != null)
            {
                _ReadLaterDataContext.Add(entityBookmark);
                _ReadLaterDataContext.SaveChanges();
            }
            return entityBookmark;
        }

        public void DeleteBookmark(BookmarkVM bookmark)
        {
            var removedBookmark = _ReadLaterDataContext.Bookmark.Where(c => c.ID == bookmark.ID).FirstOrDefault();

            if (removedBookmark != null)
            {
                _ReadLaterDataContext.Bookmark.Remove(removedBookmark);
                _ReadLaterDataContext.SaveChanges();
            }
        }

        public Task<List<BookmarkVM>> GetBookmarksByUser(string userId)
        {
            var bookmarks = _ReadLaterDataContext.Bookmark.Where(c => c.UserID == userId).ToList();

            var listOfBookmarksVM = new List<BookmarkVM>();

            if (bookmarks.Any())
            {
                foreach (var item in bookmarks)
                {
                    var bookmarkSM = new BookmarkVM();
                    bookmarkSM.ID = item.ID;
                    bookmarkSM.ShortDescription = item.ShortDescription;
                    bookmarkSM.URL = item.URL;
                    bookmarkSM.CreateDate = item.CreateDate;
                    bookmarkSM.Category = _ReadLaterDataContext.Categories.Where(c => c.ID == item.CategoryId)
                        .FirstOrDefault();
                    bookmarkSM.UserID = item.UserID;
                    listOfBookmarksVM.Add(bookmarkSM);
                }
            }
            return Task.FromResult(listOfBookmarksVM);
        }

        public BookmarkVM GetBookmarkById(int Id)
        {
            var bookmark = _ReadLaterDataContext.Bookmark.Where(c => c.ID == Id).FirstOrDefault();
            var bookmarkSM = new BookmarkVM();
            if (bookmark.URL != null)
            {
                bookmarkSM.ID = bookmark.ID;
                bookmarkSM.ShortDescription = bookmark.ShortDescription;
                bookmarkSM.URL = bookmark.URL;
                bookmarkSM.CreateDate = bookmark.CreateDate;
                bookmarkSM.UserID = bookmark.UserID;
                bookmarkSM.Category = _ReadLaterDataContext.Categories.Where(c => c.ID == bookmark.CategoryId)
                    .FirstOrDefault();
            }
            return bookmarkSM;
        }

        public List<BookmarkVM> GetBookmarks()
        {
            var bookmarks = _ReadLaterDataContext.Bookmark.ToList();

            var listOfBookmarksVM = new List<BookmarkVM>();

            if (bookmarks.Any())
            {
                foreach (var item in bookmarks)
                {
                    var bookmarkSM = new BookmarkVM();
                    bookmarkSM.ID = item.ID;
                    bookmarkSM.ShortDescription = item.ShortDescription;
                    bookmarkSM.URL = item.URL;
                    bookmarkSM.CreateDate = item.CreateDate;
                    bookmarkSM.UserID = item.UserID;
                    bookmarkSM.Category = _ReadLaterDataContext.Categories.Where(c => c.ID == item.CategoryId)
                        .FirstOrDefault();
                    listOfBookmarksVM.Add(bookmarkSM);
                }
            }
            return listOfBookmarksVM;
        }

        public void UpdateBookmark(BookmarkVM bookmark)
        {
            var ent = _ReadLaterDataContext.Bookmark
                .FirstOrDefault(c => c.ID == bookmark.ID);

            if (ent != null)
            {
                var category = _ReadLaterDataContext.Categories
                    .FirstOrDefault(cat => cat.Name == bookmark.Category.Name);

                if (category != null)
                {
                    ent.CategoryId = category.ID;
                }

                ent.UserID = bookmark.UserID;
                ent.CreateDate = bookmark.CreateDate;
                ent.ShortDescription = bookmark.ShortDescription;
                ent.URL = bookmark.URL;

                _ReadLaterDataContext.Update(ent);
                _ReadLaterDataContext.SaveChanges();
            }
        }
    }
}
