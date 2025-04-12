namespace beveikE_backend.Controllers;

using beveikE_backend.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

[ApiController]
[Route("api/qr")]
public class QrController : ControllerBase{
    // private readonly MySqlConnection _connection;
    // public QrController(MySqlConnection connection){
    //     _connection = connection;
    // }
    
    [HttpPost("generate-qr")]
    public IActionResult GenerateQrCode([FromBody] QrData qrData)
    {
        var jsonData = System.Text.Json.JsonSerializer.Serialize(qrData);

        using var qrGenerator = new QRCodeGenerator();
        using var qrCodeData = qrGenerator.CreateQrCode(jsonData, QRCodeGenerator.ECCLevel.Q);
        using var qrCode = new BitmapByteQRCode(qrCodeData);
        var qrCodeBytes = qrCode.GetGraphic(20);

        var base64Image = Convert.ToBase64String(qrCodeBytes);
        return Ok(new { ImageBase64 = $"data:image/png;base64,{base64Image}" });
        // return File(qrCodeBytes, "image/png");
    }
}