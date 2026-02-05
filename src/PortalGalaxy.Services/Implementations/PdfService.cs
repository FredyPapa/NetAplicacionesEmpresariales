using Microsoft.Extensions.Logging;
using PortalGalaxy.Dto.Request;
using PortalGalaxy.Dto.Response;
using PortalGalaxy.Services.Interfaces;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PortalGalaxy.Services.Implementations;

public class PdfService : IPdfService
{
    private readonly ITallerService _tallerService;
    private readonly ILogger<PdfService> _logger;

    // Paleta de colores personalizada
    private readonly string _colorPrimario = "#2C3E50";      // Azul oscuro elegante
    private readonly string _colorSecundario = "#3498DB";    // Azul brillante
    private readonly string _colorAccento = "#E74C3C";       // Rojo para detalles
    private readonly string _colorFondo = "#ECF0F1";         // Gris claro
    private readonly string _colorTextoClaro = "#FFFFFF";    // Blanco
    private readonly string _colorBordeTabla = "#BDC3C7";    // Gris medio

    public PdfService(ITallerService tallerService, ILogger<PdfService> logger)
    {
        _tallerService = tallerService;
        _logger = logger;
    }

    public async Task<BaseResponse<Document>> Generar(BusquedaTallerRequest request)
    {
        var response = new BaseResponse<Document>();

        try
        {
            var data = await _tallerService.ListAsync(request);
            if (data is { Success: true, TotalPages: > 0, Data: not null })
            {
                QuestPDF.Settings.CheckIfAllTextGlyphsAreAvailable = false;

                var doc = Document.Create(document =>
                {
                    document.Page(page =>
                    {
                        page.Size(PageSizes.A4.Landscape());
                        page.Margin(30);
                        page.PageColor(Colors.White);
                        page.DefaultTextStyle(x => x.FontSize(10).FontFamily("Arial"));

                        // Encabezado elegante
                        page.Header().Element(ComposeHeader);

                        // Contenido principal
                        page.Content().Element(container => ComposeContent(container, data.Data!));

                        // Pie de página
                        page.Footer().Element(ComposeFooter);
                    });
                });

                response.Data = doc;
                response.Success = true;
            }
        }
        catch (Exception ex)
        {
            response.ErrorMessage = "Error al generar el PDF";
            _logger.LogError(ex, "{ErrorMessage} {Message}", response.ErrorMessage, ex.Message);
        }

        return response;
    }

    private void ComposeHeader(IContainer container)
    {
        container.Column(column =>
        {
            // Barra superior con degradado simulado
            column.Item().Background(_colorPrimario).Height(80).Padding(15).Column(headerColumn =>
            {
                headerColumn.Item().AlignCenter().Text("GALAXY TRAINING PERÚ")
                    .FontSize(24)
                    .Bold()
                    .FontColor(_colorTextoClaro);

                headerColumn.Item().PaddingTop(5).AlignCenter().Text("Reporte de Talleres Disponibles")
                    .FontSize(14)
                    .Italic()
                    .FontColor(_colorFondo);
            });

            // Línea decorativa
            column.Item().Height(3).Background(_colorSecundario);

            // Información adicional
            column.Item().PaddingVertical(10).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text(text =>
                    {
                        text.Span("Fecha de generación: ").FontSize(9).Bold().FontColor(_colorPrimario);
                        text.Span(DateTime.Now.ToString("dd/MM/yyyy HH:mm")).FontSize(9).FontColor(Colors.Grey.Darken2);
                    });
                });
                
                row.RelativeItem().AlignRight().Column(col =>
                {
                    col.Item().Text(text =>
                    {
                        text.Span("Sistema de Gestión Académica").FontSize(9).Italic().FontColor(Colors.Grey.Darken1);
                    });
                });
            });

            column.Item().PaddingBottom(5).LineHorizontal(1).LineColor(_colorBordeTabla);
        });
    }

    private void ComposeContent(IContainer container, ICollection<TallerDtoResponse> talleres)
    {
        container.PaddingVertical(10).Column(column =>
        {
            // Información de resumen
            column.Item().PaddingBottom(15).Background(_colorFondo).Padding(10).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text(text =>
                    {
                        text.Span("Total de Talleres: ").FontSize(11).Bold().FontColor(_colorPrimario);
                        text.Span(talleres.Count.ToString()).FontSize(11).Bold().FontColor(_colorAccento);
                    });
                });
            });

            // Tabla con encabezados estilizados
            column.Item().Table(table =>
            {
                // Definición de columnas
                table.ColumnsDefinition(columns =>
                {
                    columns.ConstantColumn(40);   // ID
                    columns.RelativeColumn(3);     // Nombre
                    columns.RelativeColumn(2);     // Categoría
                    columns.RelativeColumn(2.5f);  // Instructor
                    columns.RelativeColumn(1.5f);  // Fecha
                    columns.RelativeColumn(1.5f);  // Situación
                });

                // Encabezado de la tabla
                table.Header(header =>
                {
                    header.Cell().Element(CellHeaderStyle).Text("ID").Bold();
                    header.Cell().Element(CellHeaderStyle).Text("Nombre del Taller").Bold();
                    header.Cell().Element(CellHeaderStyle).Text("Categoría").Bold();
                    header.Cell().Element(CellHeaderStyle).Text("Instructor").Bold();
                    header.Cell().Element(CellHeaderStyle).Text("Fecha de Inicio").Bold();
                    header.Cell().Element(CellHeaderStyle).Text("Situación").Bold();
                });

                // Filas de datos con alternancia de colores
                var index = 0;
                foreach (var taller in talleres)
                {
                    var isEven = index % 2 == 0;
                    var backgroundColor = isEven ? Colors.White.ToString() : _colorFondo;

                    table.Cell().Element(container => CellDataStyle(container, backgroundColor))
                        .AlignCenter().AlignMiddle()
                        .Text(taller.Id.ToString()).FontSize(9).Bold().FontColor(_colorSecundario);

                    table.Cell().Element(container => CellDataStyle(container, backgroundColor))
                        .AlignLeft().AlignMiddle()
                        .Text(taller.Nombre).FontSize(9).FontColor(Colors.Black);

                    table.Cell().Element(container => CellDataStyle(container, backgroundColor))
                        .AlignLeft().AlignMiddle()
                        .Text(taller.Categoria).FontSize(9).FontColor(Colors.Grey.Darken2);

                    table.Cell().Element(container => CellDataStyle(container, backgroundColor))
                        .AlignLeft().AlignMiddle()
                        .Text(taller.Instructor).FontSize(9).FontColor(Colors.Grey.Darken2);

                    table.Cell().Element(container => CellDataStyle(container, backgroundColor))
                        .AlignCenter().AlignMiddle()
                        .Text(taller.Fecha).FontSize(9).FontColor(Colors.Grey.Darken2);

                    table.Cell().Element(container => CellDataStyle(container, backgroundColor))
                        .AlignCenter().AlignMiddle()
                        .Element(situacionContainer => ComposeSituacion(situacionContainer, taller.Situacion));

                    index++;
                }
            });

            // Nota al pie
            column.Item().PaddingTop(15).BorderTop(1).BorderColor(_colorBordeTabla).PaddingTop(8)
                .Text("Este documento es generado automáticamente por el sistema Portal Galaxy.")
                .FontSize(8).Italic().FontColor(Colors.Grey.Darken1);
        });
    }

    private void ComposeFooter(IContainer container)
    {
        container.AlignCenter().Column(column =>
        {
            column.Item().LineHorizontal(1).LineColor(_colorBordeTabla);
            column.Item().PaddingTop(8).Row(row =>
            {
                row.RelativeItem().AlignLeft().Text(text =>
                {
                    text.Span("Galaxy Training Perú").FontSize(8).Bold().FontColor(_colorPrimario);
                    text.Span(" | Sistema de Gestión de Talleres").FontSize(8).FontColor(Colors.Grey.Darken1);
                });

                row.RelativeItem().AlignRight().Text(text =>
                {
                    text.Span("Página ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.CurrentPageNumber().FontSize(8).Bold().FontColor(_colorSecundario);
                    text.Span(" de ").FontSize(8).FontColor(Colors.Grey.Darken1);
                    text.TotalPages().FontSize(8).Bold().FontColor(_colorSecundario);
                });
            });
        });
    }

    private IContainer CellHeaderStyle(IContainer container)
    {
        return container
            .Background(_colorPrimario)
            .Padding(8)
            .BorderBottom(2)
            .BorderColor(_colorSecundario)
            .AlignCenter()
            .AlignMiddle()
            .DefaultTextStyle(x => x.FontSize(10).FontColor(_colorTextoClaro).Bold());
    }

    private IContainer CellDataStyle(IContainer container, string backgroundColor)
    {
        return container
            .Background(backgroundColor)
            .Border(0.5f)
            .BorderColor(_colorBordeTabla)
            .Padding(8)
            .MinHeight(30);
    }

    private void ComposeSituacion(IContainer container, string situacion)
    {
        var (color, text) = situacion.ToLower() switch
        {
            var s when s.Contains("activo") || s.Contains("publicado") => ("#27AE60", situacion),
            var s when s.Contains("cancelado") || s.Contains("suspendido") => ("#E74C3C", situacion),
            var s when s.Contains("borrador") || s.Contains("pendiente") => ("#F39C12", situacion),
            _ => ("#95A5A6", situacion)
        };

        container.Background(color).Padding(4).AlignCenter()
            .Text(text).FontSize(8).Bold().FontColor(_colorTextoClaro);
    }
}