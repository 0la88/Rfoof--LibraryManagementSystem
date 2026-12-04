using Rfoof_1.Dtos;
using Rfoof_1.Models;

namespace Rfoof_1.Mappers
{
    public static class CategoryMapper
    {
        public static CategoryDto ToCategoryDto(this Category categoryModel)
        {
            return new CategoryDto
            {
                Id = categoryModel.Id,
                Name = categoryModel.Name
            };
        }

        public static Category ToCategoryFromCreateDto(this CategoryDto categoryDto)
        {
            return new Category
            {
                Name = categoryDto.Name
            };
        }
    }
}