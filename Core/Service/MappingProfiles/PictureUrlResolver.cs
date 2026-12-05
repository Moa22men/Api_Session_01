using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using DominLayer.Models;
using Microsoft.Extensions.Configuration;
using Shared.DataTransferObjects;

namespace Service.MappingProfiles
{
    public class PictureUrlResolver : IValueResolver<Product, ProductDto, string>
    {
        private readonly IConfiguration _configuration;

        public PictureUrlResolver(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string Resolve(Product source, ProductDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl))
                return string.Empty;

            // Combines "https://localhost:7001/" + "images/products/..."
            return $"{_configuration["Urls:BaseUrl"]}{source.PictureUrl}";
        }
    }
}
