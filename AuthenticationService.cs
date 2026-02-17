using demo3.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demo3
{
    public static class AuthenticationService
    {
        public static async Task<Пользователи?> AuthenticateAsync(string login, string password)
        {
            using var context = new Dolgdemo3Context();
            return await context.Пользователиs
                .Include(u => u.РольСотрудникаNavigation) // ← важно!
                .FirstOrDefaultAsync(u => u.Логин == login && u.Пароль == password);
        }
    }
}
