using Batch2ApiTest.ViewModel;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ViewModel.Result;
using ViewModel;

namespace TaskManager.Repository.Services
{
    public interface IApplicationUser
    {
        public Task<List<ApplicationUserVm>> GetAll();
        public Task<bool> Add(ApplicationUserVm user);
        public Task<bool> Update(ApplicationUserVm applicationUser);
        public string Delete(string Id);
        public Task<bool> ChangePassword(string Id, string newPassword);
        public Task<RAuthenticate> Authenticate(AuthParamVm auth);

    }
}