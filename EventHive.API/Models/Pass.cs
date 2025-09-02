using System;

namespace EventHive.Api.Models
{
    public class Pass
    {
        public int Id { get; set; }

        // Keep both links, but the delete behavior will be NO ACTION.
        public int EventId { get; set; }
        public Event? Event { get; set; }

        public int BookingId { get; set; }
        public Booking? Booking { get; set; }

        // QR payload
        public string Code { get; set; } = Guid.NewGuid().ToString("N");
    }
}
