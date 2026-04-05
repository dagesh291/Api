using Api.Models;
using Api.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly ISqlService _sqlService;

    public UserController(ISqlService sqlService)
    {
        _sqlService = sqlService;
    }

    [HttpGet("{id}")]
    public IActionResult GetById(Guid id)
    {
        try
        {
            SqlParameter[] param =
            {
                new SqlParameter("@Type", "GETBYID"),
                new SqlParameter("@Id", id)
            };

            var data = _sqlService.getDatas<UserModel>("UserCrud", param);
            return Ok(data);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        try
        {
            SqlParameter[] param =
            {
                new SqlParameter("@Type", "GET")
            };

            var data = _sqlService.getDatas<UserModel>("UserCrud", param);
            return Ok(data);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPost]
    public IActionResult Save(UserModel user)
    {
        try
        {
            var json = JsonConvert.SerializeObject(user);

            SqlParameter[] param =
            {
                new SqlParameter("@Type", "INS"),
                new SqlParameter("@UserJson", json)
            };

            _sqlService.PostData("UserCrud", param);

            return Ok("Data saved successfully");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}