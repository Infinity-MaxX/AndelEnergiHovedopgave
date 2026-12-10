import { createRoot } from 'react-dom/client'
import './index.css'
import {Provider} from 'react-redux';
import { store } from './store';
import App from './App.jsx'

const rootElement= document.getElementById('root');
if(!rootElement)
  {
    throw new Error("Root not found")
  }

createRoot(document.getElementById('root')).render(
  <Provider store={store}>
    <App />
  </Provider>,
)
