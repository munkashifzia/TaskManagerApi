using Microsoft.AspNetCore.Mvc;
using Model;
using Repository.Services;
using ViewModel;

namespace TaskManagerAPI.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TaskmanageController : Controller
    {
        private ITaskmanage _repo;
        public TaskmanageController(ITaskmanage repo)
        {
            _repo = repo;
        }
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_repo.Get());
        }
        [HttpPost]
        public IActionResult Add(TaskmanageVm taskmanage)
        {
            return Ok(_repo.Add(taskmanage));
        }
        [HttpPost]
        public IActionResult Update(TaskmanageVm taskmanage)
        {
            var res = _repo.Update(taskmanage);
            return Ok(res);
        }
        [HttpPost]
        public IActionResult Delete(int Id)
        {
            var res = _repo.Delete(Id);
            return Ok(res);
        }
    }
}
