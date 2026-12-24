using Quiron.HttpClient;

namespace HttpTest
{
    public record struct TStruct(string Type, string Value);

    public class Test(HttpClient httpClient) : HttpApi(httpClient)
    {
        protected override string BaseDomain => "https://devsaa.quiron.app.br";

        public async Task TestGetAsync()
        {
            var response = await GetObjectAsync<TStruct[]>($"/api/access-profile/43/permissions"
                , "bearer", "eyJhbGciOiJQUzI1NiIsImtpZCI6IkdCdWlxcDRMb3VQWmphNTlLQ2I3V1EiLCJ0eXAiOiJKV1QifQ.eyJlbWFpbCI6InF1aXJvbi5hZGRAZ21haWwuY29tIiwibmFtZWlkIjoiM2M0NzVjYWEtMmQwNi00ZjI2LWI3ZmYtNmQ2ZTJjNDU5ZDQ0IiwidW5pcXVlX25hbWUiOiJxdWlyb24uYWRkIiwib3JnYW5pemF0aW9uQ29kZSI6ImUzMjU2NWQ5YzNjYjQ4NDM4MjE5YjJhNGQ3NjllOGU4Iiwib3JpZ2luU3lzdGVtIjoiUXVpcm9uLkluTkZTZSIsInVzZXJQaG90byI6InVzZXJzL3Bob3Rvcy91c2VyLWRlZmF1bHQucG5nIiwiZXh0ZXJuYWxDb2RlIjoiIiwicHJvZmlsZUlkIjoiNDMiLCJwcm9maWxlTmFtZSI6Ik5GUy1lIEFkbWluIiwibmJmIjoxNzk4MTM1OTA1LCJleHAiOjE3OTgxMzk1MDUsImlhdCI6MTc5ODEzNTkwNSwiaXNzIjoiaHR0cHM6Ly9kZXZzYWEucXVpcm9uLmFwcC5iciIsImF1ZCI6IklkZW50aXR5LlNBQSJ9.R021genjJooXBN4KbSeurRR4zKpp_Ref74lrSy9fiJwAkDBOPVgyIyPuNw88MIshnpTz8Y63yFUnkNdFdile7-xSh1Cr2gI1VaHOa1wtKyRfGljsgRxk0l8mPfmaWkehPoIrrHPLC9w0RcM2LOGgtYI4cRSf5NfM2FyfLdlDC8Xs2L7qTOUTOvTQzWZPEg6kEklmEUDJaIb87m7F4IPnVitS9Wt1AohEYnmHPboHFS2ySDenuDmalNPgpIynz99gr6QxsUMSRpqnFJzjnzf0VfAwz4a5icKkfIrkE6JLWP4NFQtXUu7AVBXK2C2_kI3PghCc3HQiiltxXTEoGRoTVr_SPH5ERl06CzVCI5K2jc90e7mCfs335_Rrl3f7eMFkcvJG9v4EcSyUwUNA3siwR8PIBf1L_xZuKnpPrIEMH5QCbSN1OI2ZSlIeYl2BEcIPN4erSM5b34xQgNE_uK_UD6KL7bAgRg6yGoUQ8YLqUtJGoMfSyhg5dz0HDHz2EfMP");
           
            Console.WriteLine(response);
        }
    }
}
