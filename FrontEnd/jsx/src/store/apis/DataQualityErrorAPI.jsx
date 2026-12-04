import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react';

//Define service
export const dataQualityErrorAPI = createApi({
    reducerPath:'dataQualityErrorAPI',
    baseQuery: fetchBaseQuery({baseUrl:'https://localhost:7049/'}),
    endpoints: (builder)=>{
        return{
            fetchAllQualityErrors: builder.query({
                query: () =>({
                    url:'/api/DataQualityError',
                    method: "GET"
                })
            }),
            fetchDataQualityErrorById: builder.query({
                query: (id) =>({
                    url:`api/DataQualityError/id/${id}`,
                    method: "GET"
                })
            }),
            fetchDataQualityErrorByDate: builder.query({
                query: (registrationDate) =>({
                    url:`api/DataQualityError/registration_date/${registrationDate}`,
                    method: "GET"
                })
            }),
            fetchByErrorType: builder.query({
                query:(errorType) =>({
                    url: `api/DataQualityError/error_type/${errorType}`,
                    method:"GET"
                })
            }),
            fetchSeverityCount: builder.query({
                query: (severityTypeCount) =>({
                    url: `api/DataQualityError/severity_type_count/${severityTypeCount}`,
                    method:"GET"
                })
            })

        };
    }
})

export const{
    useFetchAllQualityErrorsQuery,
    useFetchByErrorTypeQuery,
    useFetchDataQualityErrorByDateQuery,
    useFetchDataQualityErrorByIdQuery,
    useFetchSeverityCountQuery
}=dataQualityErrorAPI;
