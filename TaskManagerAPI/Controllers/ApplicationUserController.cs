using Batch2ApiTest.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Repository.Services;
using ViewModel.Result;
using ViewModel;
using Microsoft.AspNetCore.Authorization;


namespace TaskManager.API.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class ApplicationUserController : ControllerBase
    {
        private IApplicationUser _repo;
        public ApplicationUserController(IApplicationUser repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var res = await _repo.GetAll();
            return Ok(res);
        }
        [HttpPost]
        public async Task<IActionResult> Add(ApplicationUserVm user)
        {
            var res = await _repo.Add(user);
            return Ok(res);
        }
        [HttpPost]
        public async Task<IActionResult> Update(ApplicationUserVm user)
        {
            var res = await _repo.Update(user);
            return Ok(res);
        }
        [HttpPost]
        public IActionResult Delete(string Id)
        {
            var res = _repo.Delete(Id);
            return Ok(res);
        }
        [HttpPost]
        public async Task<IActionResult> ChangePassword(string id, string newPassword)
        {
            try
            {
                var result = await _repo.ChangePassword(id, newPassword);
                return result ? Ok("Password changed successfully") : StatusCode(500, "Failed to change password");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ChangePassword Exception: " + ex.Message);
                return StatusCode(500, $"Internal error: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Authenticate(AuthParamVm auth)
        {

            RAuthenticate result = await _repo.Authenticate(auth);
            return Ok(result);
        }
    }
}
