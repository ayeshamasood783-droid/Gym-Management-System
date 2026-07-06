using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Gym_Management_System
{
    public class GeminiService
    {
        // Replace with your actual Gemini API key
        private readonly string apiKey = "YOUR_GEMINI_API_KEY";
        private readonly string apiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-flash-latest:generateContent";
        public async Task<string> GenerateDietPlan(string goal, int age, double weight, double height)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string prompt = $@"You are a professional nutritionist and diet planner. 
                    Generate a detailed personalized diet plan for a person with:
                    - Fitness Goal: {goal}
                    - Age: {age} years
                    - Weight: {weight} kg
                    - Height: {height} cm

                    Please provide:
                    1. Daily calorie intake recommendation
                    2. Meal plan (Breakfast, Lunch, Snacks, Dinner)
                    3. Foods to eat and avoid
                    4. Hydration tips
                    5. Weekly diet schedule summary
                    
                    Keep the response practical and easy to follow. Format nicely with bullet points and sections.";

                    var requestBody = new
                    {
                        contents = new[]
                        {
                            new
                            {
                                parts = new[]
                                {
                                    new { text = prompt }
                                }
                            }
                        }
                    };

                    string jsonBody = JsonConvert.SerializeObject(requestBody);
                    string fullUrl = $"{apiUrl}?key={apiKey}";

                    var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                    HttpResponseMessage response = await client.PostAsync(fullUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseJson = await response.Content.ReadAsStringAsync();
                        dynamic result = JsonConvert.DeserializeObject(responseJson);
                        return result.candidates[0].content.parts[0].text.ToString();
                    }
                    else
                    {
                        return "Error calling Gemini API. Please check your API key and try again.";
                    }
                }
            }
            catch (Exception ex)
            {
                return $"Error generating diet plan: {ex.Message}";
            }
        }
    }
}