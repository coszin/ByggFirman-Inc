using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Img
{
    public int Id { get; set; }
    public byte[] ImgData { get; set; }
    public string ImageContentType { get; set; } = string.Empty;
}
