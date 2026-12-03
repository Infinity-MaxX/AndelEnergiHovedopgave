import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';

//Define service
export const customerEventAPI = createApi({
    reducerPath:'customerEventAPI',
    baseQuery: fetchBaseQuery({baseUrl:'https://localhost:7049/'}),
    endpoints: (builder)=>{
        return{
            fetchAllCustomerEvents: builder.query({
                query: () =>({
                    url:'/api/CustomerEvent',
                    method: "GET"
                })
            }),
            fetchCustomerEventById: builder.query({
                query: (id) =>({
                    url:`api/CustomerEvent/id/${id}`,
                    method: "GET"
                })
            }),
            fetchByCustomerType: builder.query({
                query: (customerType) =>({
                    url:`api/CustomerEvent/customer_type/${customerType}`,
                    method: "GET"
                })
            }),
            fetchCustomerEventByEventType: builder.query({
                query: (eventType) =>({
                    url:`api/CustomerEvent/event_type/${eventType}`,
                    method: "GET"
                })
            }),
            fetchCustomerEventByMonth: builder.query({
                query: (month) =>({
                    url:`api/CustomerEvent/month/${month}`,
                    method: "GET"
                })
            }),
            fetchCustomerEventByProductArea: builder.query({
                query: (productArea) =>({
                    url:`api/CustomerEvent/product_area/${productArea}`,
                    method: "GET"
                })
            }),
            fetchCustomerEventByReason: builder.query({
                query: (reason) =>({
                    url:`api/CustomerEvent/reason/${reason}`,
                    method: "GET"
                })
            }),
            fetchCustomerEventByChannel: builder.query({
                query: (channel) =>({
                    url:`api/CustomerEvent/sales_channel/${channel}`,
                    method: "GET"
                })
            })
        };
    }
})

export const{
    useFetchAllCustomerEventsQuery,
    useFetchCustomerEventByIdQuery,
    useFetchByCustomerTypeQuery,
    useFetchCustomerEventByEventTypeQuery,
    useFetchCustomerEventByMonthQuery,
    useFetchCustomerEventByProductAreaQuery,
    useFetchCustomerEventByReasonQuery,
    useFetchCustomerEventByChannelQuery
}=customerEventAPI;