using BiometricEnroller.Interfaces;
using BiometricEnroller.Models.DataTransfer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http;
using System.Net.Http.Json;

namespace BiometricEnroller.Services
{
    public class BiometricRepo : IBiometricRepo
    {
        private readonly HttpClient _httpClient;
        public BiometricRepo(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient("AuthService");
        }
        public async Task<IEnumerable<BaseEnrolmentDto>> EnrolBiometric(BaseEnrolmentDto enrolment)
        {
            return await DoHttpPost<BaseEnrolmentDto, IEnumerable<BaseEnrolmentDto>>("create", enrolment);
        }

        public async Task<IEnumerable<BaseEnrolmentDto>> GetEnrolments()
        {
            return await DoHttpGet<IEnumerable<BaseEnrolmentDto>>(string.Empty);
        }

        public async Task<IEnumerable<BaseEnrolmentDto>> UpdateBiometric(BaseEnrolmentDto enrolment)
        {
            return await DoHttpPut<BaseEnrolmentDto, IEnumerable<BaseEnrolmentDto>>("update", enrolment);
        }

        private async Task<TResponse> DoHttpPost<TRequest, TResponse>(string route, TRequest requestBody)
        {
            //var wrappedRequest = new DataWrapper<TRequest> { Data = requestBody };
            var serializedContent = JsonSerializer.Serialize(requestBody);
            var requestContent = new StringContent(serializedContent, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(route, requestContent);

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new Exception();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var deserializedResponse = JsonSerializer.Deserialize<TResponse>(responseString);
            
            return deserializedResponse;
        }

        private async Task<TResponse> DoHttpPut<TRequest, TResponse>(string route, TRequest requestBody)
        {
            //var wrappedRequest = new DataWrapper<TRequest> { Data = requestBody };
            var serializedContent = JsonSerializer.Serialize(requestBody);
            var requestContent = new StringContent(serializedContent, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(route, requestContent);

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new Exception();
            }

            var responseString = await response.Content.ReadAsStringAsync();
            var deserializedResponse = JsonSerializer.Deserialize<TResponse>(responseString);

            return deserializedResponse;
        }

        private async Task<TResponse> DoHttpGet<TResponse>(string route)
        {
            var response = await _httpClient.GetAsync(route);
            var responseString = await response.Content.ReadAsStringAsync();

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new Exception();
            }


            var deserializedResponse = JsonSerializer.Deserialize<TResponse>(responseString);

            return deserializedResponse;
        }
    }
}
