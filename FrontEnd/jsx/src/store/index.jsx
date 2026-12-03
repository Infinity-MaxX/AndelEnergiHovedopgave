/* imports and exports all the apis fetch functions*/

/*Imports and exports an emptystore*/
import {configureStore} from '@reduxjs/toolkit'
import { setupListeners } from '@reduxjs/toolkit/query'
import {dataQualityErrorAPI} from './apis/dataQualityErrorAPI'
import {customerEventAPI} from './apis/customerEventAPI'
//import {customerEventAPI} from './apis/customerEventAPI'

export const store= configureStore({
    reducer:{
        [dataQualityErrorAPI.reducerPath]:dataQualityErrorAPI.reducer,
        [customerEventAPI.reducerPath]:customerEventAPI.reducer,
    },
    middleware: (getDefaultMiddleware)=>
        getDefaultMiddleware().concat(dataQualityErrorAPI.middleware).concat(customerEventAPI.middleware)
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