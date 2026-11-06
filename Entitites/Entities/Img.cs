using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Entities
{
    public class Img
    {
        public int Id { get; set; }
        public ICollection<byte> ImgData { get; set; } = new List<byte>();
    }
}
