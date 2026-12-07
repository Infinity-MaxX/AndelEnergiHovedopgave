import {createApi, fetchBaseQuery} from '@reduxjs/toolkit/query/react';

//Define service
export const customerFlowStatisticsAPI = createApi({
    reducerPath:'customerFlowStatisticsAPI',
    baseQuery: fetchBaseQuery({baseUrl:'https://localhost:7049/'}),
    endpoints: (builder)=>{
        return{
            fetchCustomerFlowStatistics: builder.query({
                query: (eventTypeId) =>({
                    url:`/api/CustomerFlowStatistics/statistics/${eventTypeId}`,
                    method: "GET"
                })
            })
        };
    }
})

export const{
    useFetchCustomerFlowStatisticsQuery
}=customerFlowStatisticsAPI;