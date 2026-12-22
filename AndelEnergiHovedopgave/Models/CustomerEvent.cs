using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using System.Text.Json.Serialization;

namespace AndelEnergiHovedopgave.Models
{
    public class CustomerEvent
    {
        public int Id { get; set; }

        [NotNull]
        [JsonPropertyName("Month")]
        public DateTime DateOfEvent { get; set; }

        [NotNull]
        [JsonPropertyName("CustomerTypeId")]
        public int CustomerTypeId { get; set; }

        [NotNull]
        [JsonPropertyName("ProductAreaId")]
        public int ProductAreaId { get; set; }

        [JsonPropertyName("SalesChannelId")]
        public int? SalesChannelId { get; set; }
        

        public int EventTypeId { get; set; }

        public int EventReasonId { get; set; }
        [NotNull]
        [JsonPropertyName("Count")]
        public int Count { get; set; }


        [JsonPropertyName("EventType")]
        public string OriginalEventType { get; set; }

        [JsonPropertyName("EventReason")]
        public string OriginalEventReason { get; set; }


        public string OriginalProductArea { get; set; }
        public string OriginalCustomerType { get; set; }
        public string OriginalSalesChannel { get; set; }


        public CustomerEvent()
        {
            
        }

        /// <summary>
        /// Initializes a customer event, used when creating a new CustomerEvent.
        /// </summary>
        /// <param name="dateOfEvent">The date of the event.</param>
        /// <param name="productAreaId">The identifier of the product area.</param>
        /// <param name="customerTypeId">The identifier of the customer type.</param>
        /// <param name="eventTypeId">The identifier of the event type.</param>
        /// <param name="salesChannelId">The identifier of the sales channel, or 0 when not specified.</param>
        /// <param name="eventReason">The identifier of the event reason.</param>
        /// <param name="count">The number of customer events.</param>
        public CustomerEvent(DateTime dateOfEvent, int productAreaId, int customerTypeId, int eventTypeId, int? salesChannelId, int eventReason, int count)
        {
            DateOfEvent = dateOfEvent;
            ProductAreaId = productAreaId;
            CustomerTypeId = customerTypeId;
            EventTypeId = eventTypeId;
            SalesChannelId = salesChannelId ?? 0;
            EventReasonId = eventReason;
            Count = count;
        }

        /// <summary>
        /// Initializes a new customer event. Used when retriving a CustomerEvent from the database
        /// It preserves a potential null value for saleschannel.
        /// </summary>
        /// <param name="id">The customer event identifier.</param>
        /// <param name="dateOfEvent">The date on which the event occurred.</param>
        /// <param name="productAreaId">The identifier of the product area.</param>
        /// <param name="customerTypeId">The identifier of the customer type.</param>
        /// <param name="eventTypeId">The identifier of the event type.</param>
        /// <param name="salesChannelId">The identifier of the sales channel, or <see langword="null"/> if none applies.</param>
        /// <param name="eventReason">The identifier of the event reason.</param>
        /// <param name="count">The number of occurrences associated with the event.</param>
        public CustomerEvent(int id, DateTime dateOfEvent, int productAreaId, int customerTypeId, int eventTypeId, int? salesChannelId, int eventReason, int count)
        {
            Id = id;
            DateOfEvent = dateOfEvent;
            ProductAreaId = productAreaId;
            CustomerTypeId = customerTypeId;
            EventTypeId = eventTypeId;
            SalesChannelId = salesChannelId;
            EventReasonId = eventReason;
            Count = count;
        }
        /// <summary>
        /// Initializes a customer event with its date, classification, source details, and count.
        /// </summary>The date of the event.The identifier of the customer type.The identifier of the product area.The identifier of the sales channel.The original event type.The original reason for the event.The number of events.
        public CustomerEvent(DateTime dateOfEvent, int customerTypeId, int productAreaId, int? salesChannelId, string originalProductArea,string originalCustomerType,string originalEventType, string originalSalesChannel, string originalEventReason, int count)
        {

            DateOfEvent = dateOfEvent;
            ProductAreaId = productAreaId;
            CustomerTypeId = customerTypeId;
            OriginalEventType = originalEventType;
            SalesChannelId = salesChannelId ?? 0;
            OriginalEventReason = originalEventReason;
            Count = count;

            OriginalProductArea = originalProductArea;
            OriginalCustomerType = originalCustomerType;
            OriginalEventType = originalEventType;
            OriginalSalesChannel = originalSalesChannel;
            OriginalEventReason = originalEventReason;

        }

        public override string ToString()
        {
            return $"Id: {Id}, DateOfEvent: {DateOfEvent}, ProductAreaId: {ProductAreaId}, CustomerTypeId: {CustomerTypeId}, EventTypeId: {EventTypeId}, SalesChannelId: {SalesChannelId}, Count: {Count}";
        }
    }
}
