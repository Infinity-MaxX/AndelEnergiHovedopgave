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

        [NotNull]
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
        public CustomerEvent(int id, DateTime dateOfEvent, int productAreaId, int customerTypeId, int eventTypeId, int? salesChannelId, int eventReason, int count)
        {
            Id = id;
            DateOfEvent = dateOfEvent;
            ProductAreaId = productAreaId;
            CustomerTypeId = customerTypeId;
            EventTypeId = eventTypeId;
            SalesChannelId = salesChannelId ?? 0;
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
            return $"Id: {Id}, DateOfEvent: {DateOfEvent}, ProductAreaId: {ProductAreaId}, CustomerTypeId: {CustomerTypeId}, EventTypeId: {EventTypeId} ,SalesChannelId: {SalesChannelId}, Count: {Count}";
        }
    }
}
