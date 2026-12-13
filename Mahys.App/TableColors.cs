using System;
using System.Drawing;
using System.Windows.Forms;

namespace Mahys.App
{
    /// <summary>
    /// Les couleurs des tableaux : les défauts du programme, et leur application à un tableau.
    /// </summary>
    internal static class TableColors
    {
        // Couleurs de fond par défaut (provisoires : à ajuster).
        // Le blanc reste un choix possible de l'utilisateur, mais pas celui du programme.
        public static readonly Color DefaultScanBack = Color.FromArgb(255, 250, 240);   // jaune très pâle
        public static readonly Color DefaultReadBack = Color.FromArgb(249, 255, 242);   // vert très pâle

        /// <summary>Applique la couleur de fond, avec un texte noir ou blanc selon la luminosité.</summary>
        public static void Apply(DataGridView grid, Color back, bool stripes)
        {
            bool dark = IsDark(back);
            Color text = dark ? Color.White : Color.Black;

            grid.BackgroundColor = back;
            grid.GridColor = dark ? Color.DimGray : SystemColors.ControlDark;
            grid.DefaultCellStyle.BackColor = back;
            grid.DefaultCellStyle.ForeColor = text;
            grid.AlternatingRowsDefaultCellStyle.BackColor = stripes ? Shade(back) : back;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = text;
            grid.Invalidate();
        }

        // Part de blanc mélangée au fond pour les cellules modifiables : 0 = aucune, 1 = blanc pur.
        // Plus claire sur un fond clair ; sur un fond foncé, un simple éclaircissement.
        private const double EditableLightenLight = 0.60;
        private const double EditableLightenDark = 0.20;

        /// <summary>La couleur des cellules où l'on peut saisir : celle du tableau, éclaircie.</summary>
        public static Color EditableBack(Color back)
        {
            double part = IsDark(back) ? EditableLightenDark : EditableLightenLight;
            return Color.FromArgb(
                back.R + (int)((255 - back.R) * part),
                back.G + (int)((255 - back.G) * part),
                back.B + (int)((255 - back.B) * part));
        }

        private static bool IsDark(Color color)
        {
            double luminance = 0.299 * color.R + 0.587 * color.G + 0.114 * color.B;
            return luminance < 128;
        }

        // Une teinte voisine : un peu plus sombre pour un fond clair, un peu plus claire pour un fond foncé.
        private static Color Shade(Color color)
        {
            if (IsDark(color))
            {
                return Color.FromArgb(Math.Min(255, color.R + 22), Math.Min(255, color.G + 22), Math.Min(255, color.B + 22));
            }
            return Color.FromArgb((int)(color.R * 0.94), (int)(color.G * 0.94), (int)(color.B * 0.94));
        }
    }
}
