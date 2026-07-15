import axios, { type AxiosRequestConfig } from 'axios'

const client=axios.create({baseURL:import.meta.env.VITE_API_URL??'/api',timeout:30000})
client.interceptors.request.use(config=>{const token=sessionStorage.getItem('accessToken');if(token)config.headers.Authorization=`Bearer ${token}`;return config})
client.interceptors.response.use(response=>response,error=>{if(error.response?.status===401){sessionStorage.clear();location.assign('/login')}const body=error.response?.data;return Promise.reject(new Error(body?.detail??body?.message??error.message??'Request failed.'))})
export async function api<T = unknown>(path:string,options:RequestInit={}):Promise<T>{const headers=Object.fromEntries(new Headers(options.headers).entries());if(typeof options.body==='string'&&!headers['content-type'])headers['content-type']='application/json';const config:AxiosRequestConfig={url:path,method:(options.method??'GET') as AxiosRequestConfig['method'],headers,data:options.body};if(options.body instanceof FormData)delete (config.headers as Record<string,string>)['content-type'];const response=await client.request<T>(config);if(response.status===204)return undefined as T;return response.data}
export {client as apiClient}
