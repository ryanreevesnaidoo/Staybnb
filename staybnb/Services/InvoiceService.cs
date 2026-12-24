using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using staybnb.Models;
namespace staybnb.Services;

public class InvoiceService {
    public InvoiceService() {
        QuestPDF.Settings.License = LicenseType.Community;
    }
    public byte[] GenerateInvoice(Booking booking)
    {
        var property = booking.Property!;
        var guest = booking.Guest!;
        var host = property.Host!;
        var nights = (booking.CheckOutDate.Date - booking.CheckInDate.Date).Days;
        var invoiceNumber = $"STB-{booking.CreatedAt:yyyy}-{booking.Id:D5}";
        var invoiceDate = DateTime.Now.ToString("dd MMMM yyyy");
        var total = booking.AccommodationAmount + booking.AdditionalGuestAmount +
                    booking.CleaningFeeAmount + booking.ServiceFeeAmount;

        return Document.Create(container => {
            container.Page(page => {
                page.Size(PageSizes.A4);
                page.Margin(35);
                page.DefaultTextStyle(x => x.FontSize(10));
                page.Header().Element(header => {
                    header.Background("#102B50").Padding(22).Column(column => {
                        column.Item().Row(row => {
                            row.RelativeItem().Column(brand => {
                                brand.Item().Text("staybnb.").FontSize(30).Bold().FontColor(Colors.White);
                                brand.Item().Text("ACCOMMODATION & BOOKINGS").FontSize(8).FontColor("#D5E5F7");
                            });
                            row.RelativeItem().AlignRight().Column(info => {
                                info.Item().Text("BOOKING INVOICE").FontSize(16).Bold().FontColor(Colors.White);
                                info.Item().Text("Your stay. Your experience.").FontSize(9).FontColor("#D5E5F7");
                            });
                        });
                    });
                });
                page.Content().PaddingVertical(20).Column(column => {
                    column.Spacing(15);
                    column.Item().Row(row => {
                        row.RelativeItem().Column(details => {
                            details.Item().Text("INVOICE TO").FontSize(9).Bold().FontColor("#64748B");
                            details.Item().Text($"{guest.FirstName} {guest.LastName}").FontSize(13).Bold();
                            details.Item().Text(guest.Email ?? "Not provided");
                            details.Item().Text(guest.PhoneNumber ?? "Not provided");
                        });
                        row.RelativeItem().AlignRight().Column(details => {
                            details.Item().Text("INVOICE DETAILS").FontSize(9).Bold().FontColor("#64748B");
                            details.Item().Text(invoiceNumber).Bold();
                            details.Item().Text($"Issue date: {invoiceDate}");
                            details.Item().Text($"Booking ID: #{booking.Id}");
                            details.Item().Text("Status: APPROVED").FontColor("#15803D").Bold();
                        });
                    });
                    column.Item().PaddingTop(5).Text("BOOKING INFORMATION").FontSize(12).Bold().FontColor("#102B50");
                    column.Item().Background("#F1F5F9").Padding(14).Column(info => {
                        info.Spacing(6);
                        info.Item().Text(property.Title).FontSize(14).Bold();
                        info.Item().Text($"{property.Address}, {property.City}");
                        info.Item().Row(row => {
                            row.RelativeItem().Text($"Check-in: {booking.CheckInDate:dd MMM yyyy}");
                            row.RelativeItem().Text($"Check-out: {booking.CheckOutDate:dd MMM yyyy}");
                        });
                        info.Item().Row(row => {
                            row.RelativeItem().Text($"Guests: {booking.Travelers}");
                            row.RelativeItem().Text($"Nights: {nights}");
                        });
                    });
                    column.Item().Text("HOST INFORMATION").FontSize(12).Bold().FontColor("#102B50");
                    column.Item().Column(hostInfo => {
                        hostInfo.Spacing(4);
                        hostInfo.Item().Text($"{host.FirstName} {host.LastName}");
                        hostInfo.Item().Text(host.Email ?? "Not provided");
                        hostInfo.Item().Text(host.PhoneNumber ?? "Not provided");
                    });
                    column.Item().PaddingTop(5).Text("FINANCIAL BREAKDOWN").FontSize(12).Bold().FontColor("#102B50");
                    column.Item().Table(table => {
                        table.ColumnsDefinition(columns => {
                            columns.RelativeColumn(4);
                            columns.RelativeColumn(1.5f);
                        });
                        table.Header(header => {
                            header.Cell().Background("#102B50").Padding(9).Text("DESCRIPTION").Bold().FontColor(Colors.White);
                            header.Cell().Background("#102B50").Padding(9).AlignRight().Text("AMOUNT").Bold().FontColor(Colors.White);
                        });
                        AddTableRow(table, $"Accommodation ({nights} nights)", booking.AccommodationAmount);
                        if (booking.AdditionalGuestAmount > 0)
                        {
                            AddTableRow(table, "Additional guest charges", booking.AdditionalGuestAmount);
                        }
                        AddTableRow(table, "Cleaning fee", booking.CleaningFeeAmount);
                        AddTableRow(table, "Service fee", booking.ServiceFeeAmount);
                    });
                    column.Item().AlignRight().Width(230).Background("#102B50").Padding(15).Column(totalBox => {
                        totalBox.Item().Text("TOTAL AMOUNT DUE").FontSize(9).FontColor("#D5E5F7");
                        totalBox.Item().Text($"R {total:N2}").FontSize(23).Bold().FontColor(Colors.White);
                    });
                    column.Item().PaddingTop(5).Text("PAYMENT OPTIONS").FontSize(12).Bold().FontColor("#102B50");
                    column.Item().Background("#F8FAFC").Border(1).BorderColor("#E2E8F0").Padding(12).Column(payment => {
                        payment.Spacing(7);
                        payment.Item().Text("ONLINE PAYMENT: Coming soon (demonstration only).");
                        payment.Item().Text("BANK TRANSFER: Demonstration banking details. Please contact your host for payment arrangements.");
                        payment.Item().Text("PAYMENT UPON ARRIVAL: Subject to host arrangements.");
                        payment.Item().Text("These payment options are illustrative only. No payments are processed through this invoice.").FontSize(8).Italic().FontColor("#64748B");
                    });
                    column.Item().PaddingTop(8).AlignCenter().Column(footer => {
                        footer.Item().Text("THANK YOU FOR CHOOSING STAYBNB").Bold().FontSize(11).FontColor("#102B50");
                        footer.Item().Text("We look forward to making your stay memorable.").FontSize(9).FontColor("#64748B");
                    });
                });
                page.Footer().AlignCenter().Column(footer => {
                    footer.Item().LineHorizontal(1).LineColor("#CBD5E1");
                    footer.Item().PaddingTop(8).Text("STAYBNB | Accommodation & Booking Platform | South Africa").FontSize(8).FontColor("#64748B");
                    footer.Item().Text("This document is a booking invoice generated by Staybnb.").FontSize(8).FontColor("#64748B");
                });
            });
        }).GeneratePdf();
    }
    private static void AddTableRow(TableDescriptor table, string description, decimal amount) {
        table.Cell().BorderBottom(1).BorderColor("#E2E8F0").Padding(9).Text(description);
        table.Cell().BorderBottom(1).BorderColor("#E2E8F0").Padding(9).AlignRight().Text($"R {amount:N2}");
    }
}