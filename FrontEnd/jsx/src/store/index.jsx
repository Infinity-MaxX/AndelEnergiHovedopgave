/* imports and exports all the apis fetch functions*/

/*Imports and exports an emptystore*/
import {configureStore} from '@reduxjs/toolkit'
import { setupListeners } from '@reduxjs/toolkit/query'
import {dataQualityErrorAPI} from './apis/dataQualityErrorAPI'
import {customerEventAPI} from './apis/customerEventAPI'
import {customerFlowStatisticsAPI} from './apis/CustomerFlowStatisticsAPI'

export const store= configureStore({
    reducer:{
        [dataQualityErrorAPI.reducerPath]:dataQualityErrorAPI.reducer,
        [customerEventAPI.reducerPath]:customerEventAPI.reducer,
        [customerFlowStatisticsAPI.reducerPath]:customerFlowStatisticsAPI.reducer,
    },
    middleware: (getDefaultMiddleware)=>
        getDefaultMiddleware().concat(dataQualityErrorAPI.middleware).concat(customerEventAPI.middleware).concat(customerFlowStatisticsAPI.middleware)
})

setupListeners(store.dispatch)

export{
    useFetchAllQualityErrorsQuery,
    useFetchByErrorTypeQuery,
    useFetchDataQualityErrorByDateQuery,
    useFetchDataQualityErrorByIdQuery,
    useFetchSeverityCountQuery,
} from './apis/dataQualityErrorAPI'

export{
    useFetchAllCustomerEventsQuery,
    useFetchCustomerEventByIdQuery,
    useFetchByCustomerTypeQuery,
    useFetchCustomerEventByEventTypeQuery,
    useFetchCustomerEventByMonthQuery,
    useFetchCustomerEventByProductAreaQuery,
    useFetchCustomerEventByReasonQuery,
    useFetchCustomerEventByChannelQuery
} from './apis/customerEventAPI'

export{
    useFetchCustomerFlowStatisticsQuery
} from './apis/CustomerFlowStatisticsAPI'