using Application.Interfaces;
using Application.IRepository;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class ImgService : IImgService
    {
        private readonly IImgRepository _repository;
        public ImgService(IImgRepository repository)
        {
            _repository = repository;
        }

        public async Task CreateAsync(Img img)
        {
            await _repository.CreateAsync(img);
        }
        public async Task<Img> UpdateAsync(Img img)
        {
            return await _repository.UpdateAsync(img);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<Img> GetImgByIdAsync(int id)
        {
            return await _repository.GetImgByIdAsync(id);
        }

        public async Task<IEnumerable<Img>> GetAllImgAsync()
        {
            return await _repository.GetAllImgAsync();
        }

    }
}