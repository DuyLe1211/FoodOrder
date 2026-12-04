using Server.Data;
using Server.Network;
using Shared.DTOs.Auth;
using Shared.Models;
using Shared.Protocol;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;

namespace Server.Services
{
    public class AuthService
    {
        private const int LOOP = 600_000;
        // Goi khi dang ky
        public static (string Salt, string Bam) Create(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, LOOP, HashAlgorithmName.SHA256, 32);
            return (Convert.ToBase64String(salt), Convert.ToBase64String(hash));
        }
        // Goi khi dang nhap
        public static bool Check(string password, string saveSalt, string saveHash)
        {
            byte[] salt = Convert.FromBase64String(saveSalt);
            byte[] pastHash = Convert.FromBase64String(saveHash);
            byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(password, salt, LOOP, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(pastHash, newHash);
        }

        public async Task<bool> LogInAsync(NetworkStream stream, Packet packet)
        {
            if (packet.BodyBytes == null) return false;

            var payload = Packet.Unpack<LogInRequestPayload>(packet.BodyBytes);

            if (payload == null) return false;

            var userRepo = new UserRepository();
            User? user = await userRepo.GetByPhoneNumber(payload.PhoneNumber);

            if (user == null) return false; // phai return cai response ve cho user nua, nho fix

            var responsePayload = new LogInResponsePayload();

            if (!Check(payload.Password, user.Salt, user.PasswordHashed))
            {
                responsePayload.Message = "Sai Mat Khau";
            } 
            else
            {
                responsePayload.Success = true;
                responsePayload.User = user;
            }

            var response = Packet.Pack<LogInResponsePayload>(MessageType.S2C_LoginResponse, responsePayload);

            return await PacketStream.WriteAsync(stream, response);
        }

        public async Task<bool> RegisterAsync(NetworkStream stream, Packet packet)
        {
            if (packet.BodyBytes == null) return false;

            var payload = Packet.Unpack<RegisterRequestPayload>(packet.BodyBytes);

            if (payload == null) return false;

            var userRepo = new UserRepository();

            var responsePayload = new RegisterResponsePayload();

            var (salt, passwordHashed) = Create(payload.Password);

            responsePayload.Success = await userRepo.InsertNewCustomer(payload.PhoneNumber, passwordHashed, salt, payload.Name, payload.Email);

            var response = Packet.Pack<RegisterResponsePayload>(MessageType.S2C_RegisterResponse, responsePayload);

            return await PacketStream.WriteAsync(stream, response);
        }
    }
}
