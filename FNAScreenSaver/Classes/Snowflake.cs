using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FNAScreenSaver.Classes
{
    /// <summary>
    /// Параметры снежинок
    /// </summary>
    public class Snowflake
    {
        /// <summary>
        /// Местоположение снежинки по X
        /// </summary>
        public int X { get; set; }

        /// <summary>
        /// Местоположение снежинки по Y
        /// </summary>
        public int Y { get; set; }

        /// <summary>
        /// Размер снежинки
        /// </summary>
        public int Size { get; set; }

        /// <summary>
        /// Скорость снежинки
        /// </summary>
        public int Speed { get; set; }
    }
}