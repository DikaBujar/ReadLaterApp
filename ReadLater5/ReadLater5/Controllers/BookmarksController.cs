using Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Services.Interfaces;
using Services.ServiceModels;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace ReadLater5.Controllers
{
    [Authorize]
    public class BookmarksController : Controller
    {
        IBookmarkService _iBookmarkService;

        private ICategoryService _iCategoryService;
        private IClickService _iClickService;
        private ReadLaterDataContext _readLaterDataContext;
        public BookmarksController(IBookmarkService bookmarkService, ICategoryService iCategoryService, IClickService iClickService, ReadLaterDataContext readLaterDataContext)
        {
            _iBookmarkService = bookmarkService;
            _iCategoryService = iCategoryService;
            _iClickService = iClickService;
            _readLaterDataContext = readLaterDataContext;
        }

        // GET: Bookmarks
        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            List<BookmarkVM> model = _iBookmarkService.GetBookmarksByUser(userId).Result;
            return View(model);
        }

        // GET: Bookmarks/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return new StatusCodeResult(Microsoft.AspNetCore.Http.StatusCodes.Status400BadRequest);
            }
            BookmarkVM bookmark = _iBookmarkService.GetBookmarkById((int)id);
            if (bookmark == null)
            {
                return new StatusCodeResult(Microsoft.AspNetCore.Http.StatusCodes.Status404NotFound);
            }
            return View(bookmark);
        }

        // GET: Bookmarks/Create
        public IActionResult Create()
        {
            var categories = _iCategoryService.GetCategories().Select(x => x.Name);

            if (categories.Any())
            {
                var itemList = new List<SelectListItem>();

                foreach (var item in categories)
                {
                    var selItem = new SelectListItem
                    {
                        Value = item,
                        Text = item
                    };

                    itemList.Add(selItem);
                }
                ViewBag.select2 = new SelectList(itemList, "Value", "Text");
            }
            else
            {
                ViewBag.select2 = null;
            }
            return View();
        }

        // POST: Bookmarks/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(BookmarkVM bookmark)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var bookmarkId = _iCategoryService.GetCategory(bookmark.Category.Name);

                if (bookmarkId != null)
                {
                    bookmark.CategoryId = bookmarkId.ID;
                }

                if (userId != "")
                {
                    bookmark.UserID = userId;
                }

                _iBookmarkService.CreateBookmark(bookmark);
                return RedirectToAction("Index");
            }
            return View(bookmark);
        }

        // GET: Bookmarks/Edit/5
        public IActionResult Edit(int id)
        {
            var bookmark = _iBookmarkService.GetBookmarkById(id);

            if (bookmark == null)
            {
                return NotFound();
            }

            bookmark.Categories = _readLaterDataContext.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Name,
                    Text = c.Name
                }).ToList();

            return View(bookmark);
        }

        //POST: Bookmarks/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Edit(BookmarkVM bookmark)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        //        if (userId != "")
        //        {
        //            bookmark.UserID = userId;
        //        }
        //        _iBookmarkService.UpdateBookmark(bookmark);
        //        return RedirectToAction("Index");
        //    }
        //    return View(bookmark);
        //}

        // GET: Bookmarks/Delete/5

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(BookmarkVM bookmark)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (!string.IsNullOrEmpty(userId))
                {
                    bookmark.UserID = userId;
                }

                _iBookmarkService.UpdateBookmark(bookmark);
                return RedirectToAction("Index");
            }

            bookmark.Categories = _readLaterDataContext.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Name,
                    Text = c.Name
                }).ToList();

            return View(bookmark);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new StatusCodeResult(Microsoft.AspNetCore.Http.StatusCodes.Status400BadRequest);
            }
            BookmarkVM bookmark = _iBookmarkService.GetBookmarkById((int)id);
            if (bookmark == null)
            {
                return new StatusCodeResult(Microsoft.AspNetCore.Http.StatusCodes.Status404NotFound);
            }
            return View(bookmark);
        }

        // POST: Bookmarks/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            BookmarkVM bookmark = _iBookmarkService.GetBookmarkById(id);
            _iBookmarkService.DeleteBookmark(bookmark);
            return RedirectToAction("Index");
        }

        [AllowAnonymous]
        public IActionResult AddClick(string url)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _iClickService.AddClick(url, userId);

            return Redirect(url);
        }
    }
}
