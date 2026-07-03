using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using ProyactoFin.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iText.IO.Image;
using iText.Layout.Properties;
using iText.Layout.Borders;
using iText.Kernel.Colors;

namespace ProyactoFin.Reports
{
    public class PdfReportGenerator
    {
        public void Generate(string path, FacturaReporte data)
        {
            PdfWriter writer = new PdfWriter(path);
            PdfDocument pdf = new PdfDocument(writer);
            Document document = new Document(pdf);

            // LOGO
            string logoPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Resources",
                "logo.png");

            if (File.Exists(logoPath))
            {
                ImageData imageData = ImageDataFactory.Create(logoPath);

                iText.Layout.Element.Image logo =
                new iText.Layout.Element.Image(imageData);

                logo.SetWidth(80);

                document.Add(logo);
            }

            // TÍTULO
            Paragraph titulo = new Paragraph("FACTURA")
                
                .SetFontSize(22)
                .SetTextAlignment(TextAlignment.CENTER);

            document.Add(titulo);

            document.Add(new Paragraph(" "));

            // INFORMACIÓN
            Table info = new Table(2);
            info.SetWidth(UnitValue.CreatePercentValue(100));

            info.AddCell("Número");
            info.AddCell(data.NumeroFactura);

            info.AddCell("Fecha");
            info.AddCell(data.Fecha.ToShortDateString());

            document.Add(info);

            document.Add(new Paragraph(" "));

            // CLIENTE
            document.Add(
                new Paragraph("CLIENTE")
                
                .SetFontSize(15));

            Table cliente = new Table(2);

            cliente.SetWidth(UnitValue.CreatePercentValue(100));

            cliente.AddCell("Nombre");
            cliente.AddCell(data.Cliente);

            cliente.AddCell("Documento");
            cliente.AddCell(data.Documento);

            document.Add(cliente);

            document.Add(new Paragraph(" "));

            // DETALLE
            document.Add(
                new Paragraph("DETALLE")
                
                .SetFontSize(15));

            Table tabla = new Table(3);

            tabla.SetWidth(UnitValue.CreatePercentValue(100));

            tabla.AddHeaderCell("Vehículo");
            tabla.AddHeaderCell("VIN");
            tabla.AddHeaderCell("Precio");

            decimal subtotal = 0;

            foreach (var item in data.Vehiculos)
            {
                tabla.AddCell(item.Marca + " " + item.Modelo);
                tabla.AddCell(item.VIN);
                tabla.AddCell(item.Precio.ToString("N2"));

                subtotal += item.Precio;
            }

            document.Add(tabla);

            document.Add(new Paragraph(" "));

            // TOTALES
            Table total = new Table(2);

            total.SetHorizontalAlignment(
              iText.Layout.Properties.HorizontalAlignment.RIGHT);
            total.SetWidth(250);

            total.AddCell("Subtotal");
            total.AddCell(subtotal.ToString("N2"));

            total.AddCell("Impuestos");
            total.AddCell("0.00");

            Cell c1 = new Cell();
            c1.Add(new Paragraph("TOTAL"));
            total.AddCell(c1);

            Cell c2 = new Cell();
            c2.Add(new Paragraph(data.Total.ToString("N2")));
            total.AddCell(c2);

            document.Add(total);

            document.Add(new Paragraph(" "));

            // PIE DE PÁGINA
            document.Add(
                new Paragraph("Gracias por su compra.")
                .SetTextAlignment(TextAlignment.CENTER));

            document.Add(
                new Paragraph("Concesionaria MotorsDan")
                .SetTextAlignment(TextAlignment.CENTER));

            document.Close();
        }
    }
}