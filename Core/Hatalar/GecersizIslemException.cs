using System;

namespace GorevTakipKonsol.Hatalar
{
    public class GecersizIslemException : Exception
    {
        public GecersizIslemException(string mesaj)
            : base(mesaj)
        {
        }
    }
}