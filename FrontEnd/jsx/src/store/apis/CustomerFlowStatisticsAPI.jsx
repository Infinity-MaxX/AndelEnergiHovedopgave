import {createApi, fetchBaseQuery} from '@reduxjs/toolkit/query/react';

//Define service
export const statisticsAPI = createApi({
    reducerPath:'CustomerFlowStatisticsAPI',
    baseQuery: fetchBaseQuery({baseUrl:'https://localhost:7049/'}),
    endpoints: (builder)=>{
        return{
            fetchCustomerFlowStatistics: builder.query({
                query: () =>({
                    url:'/api/CustomerFlowStatistics',
                    method: "GET"
                })
            })
        };
    }
})

export const{
    useFetchCustomerFlowStatisticsQuery
}=statisticsAPI;