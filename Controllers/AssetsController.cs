using LaptopService.Core.Services.AssetServices.Interface;
using LaptopService.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace LaptopWebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _assetService;

        public AssetsController(IAssetService assetService)
        {
            _assetService = assetService;
        }

        [HttpPost]
        public async Task<IActionResult> AddAsset([FromBody] Asset asset)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(asset.AssetId))
                    return BadRequest("AssetId is required.");

                var result = await _assetService.AddAsset(asset);
                if (result == null)
                    return Conflict("AssetId must be unique.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetAssetSummary()
        {
            try
            {
                var summary = await _assetService.GetAssetSummary();
                return Ok(summary);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAssets([FromQuery] string? type, [FromQuery] string? employeeId)
        {
            try
            {
                var assets = await _assetService.GetAssets(type, employeeId);
                return Ok(assets);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsset(int id)
        {
            try
            {
                var success = await _assetService.DeleteAsset(id);
                if (!success) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpPut("edit/{id}")]
        public async Task<IActionResult> UpdateAsset(int id, [FromBody] Asset updated)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(updated.AssetId))
                    return BadRequest("AssetId is required.");

                var result = await _assetService.UpdateAsset(id, updated);
                if (result == null)
                    return Conflict("AssetId must be unique or asset not found.");

                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpGet("export")]
        public async Task<IActionResult> ExportAssets([FromQuery] string? type)
        {
            try
            {
                var csv = await _assetService.ExportAssets(type);
                return File(Encoding.UTF8.GetBytes(csv), "text/csv", "assets.csv");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpGet("types")]
        public async Task<IActionResult> GetTypes()
        {
            var types = await _assetService.GetTypes();
            return Ok(types);
        }

        [HttpPost("types")]
        public async Task<IActionResult> AddType([FromBody] string name)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(name)) return BadRequest();
                var success = await _assetService.AddType(name);
                if (!success) return Conflict();
                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsset(int id)
        {
            try
            {
                var asset = await _assetService.GetAsset(id);
                if (asset == null) return NotFound();
                return Ok(asset);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpGet("export-all")]
        public async Task<IActionResult> ExportAllAssets()
        {
            try
            {
                var csv = await _assetService.ExportAllAssets();
                return File(Encoding.UTF8.GetBytes(csv), "text/csv", "all-assets.csv");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpGet("vendors")]
        public async Task<IActionResult> GetVendors()
        {
            try
            {
                var vendors = await _assetService.GetVendors();
                return Ok(vendors);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpPost("vendors")]
        public async Task<IActionResult> AddVendor([FromBody] Vendor vendor)
        {
            try
            {
                var result = await _assetService.AddVendor(vendor);
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpPut("vendors/{id}")]
        public async Task<IActionResult> EditVendor(int id, [FromBody] Vendor vendor)
        {
            try
            {
                var result = await _assetService.EditVendor(id, vendor);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpDelete("vendors/{id}")]
        public async Task<IActionResult> DeleteVendor(int id)
        {
            try
            {
                var success = await _assetService.DeleteVendor(id);
                if (!success) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpGet("employees")]
        public async Task<IActionResult> GetEmployees()
        {
            try
            {
                var employees = await _assetService.GetEmployees();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpPost("employees")]
        public async Task<IActionResult> AddEmployee([FromBody] Employee employee)
        {
            try
            {
                var result = await _assetService.AddEmployee(employee);
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpPut("employees/{id}")]
        public async Task<IActionResult> EditEmployee(string id, [FromBody] Employee employee)
        {
            try
            {
                var result = await _assetService.EditEmployee(id, employee);
                if (result == null) return NotFound();
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpDelete("employees/{id}")]
        public async Task<IActionResult> DeleteEmployee(string id)
        {
            try
            {
                var success = await _assetService.DeleteEmployee(id);
                if (!success) return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        [HttpGet("by-employee/{employeeId}")]
        public IActionResult GetAssetsByEmployee(string employeeId)
        {
            try
            {
                var assets = _assetService.GetAssetsByEmployee(employeeId);
                return Ok(assets);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}