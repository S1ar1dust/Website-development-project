using _01_07_2025_tutorial_razor_pages.Data;
using _01_07_2025_tutorial_razor_pages.Models;
using Microsoft.AspNetCore.Http;
using System;

namespace _01_07_2025_tutorial_razor_pages.Services
{
    public class UserContext : IUserContext
    {
        private readonly _01_07_2025_tutorial_razor_pagesContext _db;
        private readonly IHttpContextAccessor _http;

        private User? _user;

        public UserContext(_01_07_2025_tutorial_razor_pagesContext db, IHttpContextAccessor http)
        {
            _db = db;
            _http = http;
        }

        public int? UserId
        {
            get
            {
                return _http.HttpContext?.Session.GetInt32("UserId");
            }
        }
        public bool IsAuthenticated => UserId.HasValue;

        public User? CurrentUser
        {
            get
            {
                if (!UserId.HasValue)
                {
                    return null;
                }
                if (_user == null)
                {
                    _user = _db.User.FirstOrDefault(u => u.Id == UserId.Value);
                }
                    
                
                return _user;
            }
        }

        public bool IsInstructor => CurrentUser?.IsInstructor ?? false;

    }
}
