using System.Text.Json;
using Service.Rest;
using System;
using System.Diagnostics;
using System.Text;

namespace Service.Descriptors
{
    /// <summary>
    /// HTTP Response descriptor class
    /// </summary>
    public sealed class HttpResponse
    {
        private static JsonSerializerOptions _options;

        /// <summary>
        /// Gets the numeric status code for the response.
        /// </summary>
        /// <remarks>Represents an HTTP status code (typically in the 100-599 range).</remarks>
        public int StatusCode { get; set; }

        /// <summary>
        /// Gets or sets the body text.
        /// </summary>
        /// <remarks>Initialized to an empty string to avoid null references.</remarks>
        public string Body { get; set; } = "";

        /// <summary>
        /// Reply message
        /// </summary>
        public string Message { get; set; } = null;

        static HttpResponse()
        {
            _options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
        }

        /// <summary>
        /// Formats the instance as an HTTP/1.1 response string with a status line, headers, and a JSON body.   
        /// </summary>
        /// <remarks>StatusCode is mapped to a reason phrase: 200 -> 'OK', 400 -> 'Bad Request', 404 ->
        /// 'Not Found'; all other codes use 'Internal Server Error'. Content-Length is derived from the UTF-8 byte
        /// length of Body.</remarks>
        /// <returns>A string containing the HTTP/1.1 status line, Content-Type: application/json, Content-Length computed from
        /// the UTF-8 encoded Body, and the Body payload.</returns>
        public override string ToString()
        {
            string statusText = "";
            switch (StatusCode)
            {
                case 200:
                    statusText = "OK";
                    break;
                case 400:
                    statusText = "Bad Request";
                    break;
                case 404:
                    statusText = "Not Found";
                    break;

                default:
                    statusText = "Internal Server Error";
                    break;
            };

            string actualBody = PackBody();
            var bodyBytes = Encoding.UTF8.GetBytes(actualBody);
            string reply = $@"HTTP/1.1 {StatusCode} {statusText}" + Environment.NewLine;
            reply += $"Content-Type: application/json" + Environment.NewLine;
            reply += $"Content-Length: {bodyBytes.Length}" + Environment.NewLine;
            reply += Environment.NewLine;
            reply += $"{actualBody}";
            return reply;
        }

        private string PackBody()
        {
            string retValue = "";
            if (string.IsNullOrEmpty(Body))
            {
                if (!string.IsNullOrEmpty(Message))
                {
                    BodyData tmp = new BodyData();
                    tmp.Values.Add("message", Message);
                    retValue = JsonSerializer.Serialize(tmp, _options);
                }
            }
            else
            {
                retValue = Body;
            }

            return retValue;
        }

        /// <summary>
        /// Response helper method that sets the StatusCode to 200 (OK).
        /// </summary>
        public void SetOk()
        {
            StatusCode = 200;
        }

        /// <summary>
        /// Response helper method that sets the StatusCode to 404 (Not Found).
        /// </summary>
        public void SetNotFound()
        {
            StatusCode = 404;
        }

        /// <summary>
        /// Response helper method that sets the StatusCode to 400 (Bad Request).
        /// </summary>
        public void SetBadRequest()
        {
            StatusCode = 400;
        }

        /// <summary>
        /// Response helper method that sets the StatusCode to 500 (Internal Server Error).
        /// </summary>
        public void SetInternalServerError()
        {
            StatusCode = 500;
        }
    }
}
