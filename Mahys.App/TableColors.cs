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
