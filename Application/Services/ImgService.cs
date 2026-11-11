using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ImgService : IImgService
    {
        private readonly IImgRepository _imgRepository;
        public ImgService(IImgRepository imgRepository)
        {
            _imgRepository = imgRepository;
        }

        public async Task CreateAsync(Img img)
        {
            await _imgRepository.CreateAsync(img);
        }
        public async Task<Img> UpdateAsync(Img img)
        {
            return await _imgRepository.UpdateAsync(img);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _imgRepository.DeleteAsync(id);
        }

        public async Task<Img> GetImgByIdAsync(int id)
        {
            return await _imgRepository.GetImgByIdAsync(id);
        }

        public async Task<IEnumerable<Img>> GetAllImgAsync()
        {
            return await _imgRepository.GetAllImgAsync();
        }

    }
}