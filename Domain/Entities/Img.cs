using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Img
    {
        public int Id { get; set; }
        public ICollection<byte> ImgData { get; set; } = new List<byte>();
        public string ImageContentType { get; set; } = string.Empty;
    }
}
