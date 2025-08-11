using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern2_Piece_jointe_D.Z_18._07._25
{
    public class TextEditor
    {
        private ITextFormatter formatter;

        public TextEditor(ITextFormatter formatter)
        {
            this.formatter = formatter;
        }

        public void SetFormatter(ITextFormatter newFormatter)
        {
            formatter = newFormatter;
        }

        public string FormatText(string text)
        {
            return formatter.Format(text);
        }
    }
}

