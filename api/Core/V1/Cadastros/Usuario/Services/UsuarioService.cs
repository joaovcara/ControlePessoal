using Core.V1.Cadastros.Usuario.Models;
using Core.V1.Cadastros.Usuario.Interfaces.Services;
using Core.V1.Cadastros.Usuario.Interfaces.Repositories;
using Core.Utils;
using Npgsql;
using System.Security.Cryptography;

namespace Core.V1.Cadastros.Usuario.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordResetTokenRepository _passwordResetTokenRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository, IPasswordResetTokenRepository passwordResetTokenRepository)
        {
            _usuarioRepository = usuarioRepository;
            _passwordResetTokenRepository = passwordResetTokenRepository;
        }

        public async Task<int> AddAsync(UsuarioRequest usuarioRequest)
        {
            return await _usuarioRepository.AddAsync(usuarioRequest);
        }

        public async Task<int> UpdateAsync(int id, UsuarioRequest usuarioRequest)
        {
            return await _usuarioRepository.UpdateAsync(id, usuarioRequest);
        }

        public async Task<int> DeleteAsync(int id)
        {
            return await _usuarioRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<UsuarioModel>> GetAllAsync()
        {
            return await _usuarioRepository.GetAllAsync();
        }

        public async Task<UsuarioModel> GetByIdAsync(int id)
        {
            return await _usuarioRepository.GetByIdAsync(id);
        }

        public async Task<int> UpdatePasswordAsync(int id, string password)
        {
            return await _usuarioRepository.UpdatePasswordAsync(id, password);
        }

        public async Task<string?> GeneratePasswordResetTokenAsync(string email)
        {
            var user = await _usuarioRepository.GetUserByEmailAsync(email);
            if (user == null)
                return null;

            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

            // Armazenar o token no banco de dados
            var tokenData = new PasswordResetToken
            {
                Token = token,
                Email = email,
                Expiration = DateTime.UtcNow.AddHours(1)
            };
            await _passwordResetTokenRepository.AddAsync(tokenData);

            return token;
        }

        public async Task<bool> ResetPasswordAsync(string email, string token, string newPassword)
        {
            var tokenData = await _passwordResetTokenRepository.GetByTokenAsync(token);

            if (tokenData == null || tokenData.Email != email || tokenData.Expiration < DateTime.UtcNow)
                return false;

            // Excluir o token após usá-lo
            await _passwordResetTokenRepository.DeleteAsync(tokenData);

            await _usuarioRepository.UpdatePasswordByEmailAsync(email, newPassword);
            return true;
        }

        public async Task<UsuarioPerfil> GetPerfilAsync(int id)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);
            return new UsuarioPerfil
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Usuario = usuario.Usuario,
                Email = usuario.Email,
                DataCadastro = usuario.DataCadastro,
                Ativo = usuario.Ativo
            };
        }

        public async Task UpdatePerfilAsync(int id, PerfilUpdateRequest request)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);

            if (await _usuarioRepository.ExistsUsuarioAsync(request.Usuario, id))
                throw new InvalidOperationException("Este nome de usuário já está em uso.");

            if (await _usuarioRepository.ExistsEmailAsync(request.Email, id))
                throw new InvalidOperationException("Este e-mail já está em uso.");

            try
            {
                await _usuarioRepository.UpdateAsync(id, new UsuarioRequest
                {
                    Id = id,
                    Nome = request.Nome,
                    Usuario = request.Usuario,
                    Email = request.Email,
                    Ativo = usuario.Ativo
                });
            }
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                throw new InvalidOperationException("Usuário ou e-mail já está em uso.");
            }
        }

        public async Task<bool> ChangePasswordAsync(int id, ChangePasswordRequest request)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(id);

            if (!CriptografaSenha.VerifyPassword(request.SenhaAtual, usuario.HashSenha, usuario.Salt))
                return false;

            await _usuarioRepository.UpdatePasswordAsync(id, request.NovaSenha);
            return true;
        }
    }
}
