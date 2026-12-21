using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Text.Json.Serialization;
namespace NetLabUI.Lab4.Bai7.Bai7.Share
{
    internal class DishModel
    {
        [JsonPropertyName("id")]
        public int? id { get; set; }
        [JsonPropertyName("ten_mon_an")]
        public string? name { get; set; }
        [JsonPropertyName("gia")]
        public decimal price { get; set; }
        [JsonPropertyName("mo_ta")]
        public string? description { get; set; }
        [JsonPropertyName("hinh_anh")]
        public string? imageUrl { get; set; }
        [JsonPropertyName("dia_chi")]
        public string? address { get; set; }
        [JsonPropertyName("nguoi_dong_gop")]
        public string? contributor { get; set; }
    }
    internal class PageInfo
    {
        [JsonPropertyName("current")]
        public int current { get; set; }
        [JsonPropertyName("pageSize")]
        public int pageSize { get; set; }
        [JsonPropertyName("total")]
        public int total { get; set; }
    }
    internal class ListDishModelResponse
    {
        [JsonPropertyName("data")]
        public List<DishModel>? data { get; set; }
        [JsonPropertyName("pagination")]
        public PageInfo? pageInfo { get; set; }
    }
}
