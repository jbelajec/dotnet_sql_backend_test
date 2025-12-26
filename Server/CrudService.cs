using System;
using System.Collections.Generic;
using System.Text;
using Shared;

namespace Server
{
    public class CrudService
    {
        private readonly SqlLogger _logger = new();
        private readonly CharacterRepository _repo = new();

        public Response Handle(Request req)
        {
            return req.Action.ToUpper() switch
            {
                "CREATE" => Create(req.Data),
                "READ ALL" => ReadAll(),
                "READ ID" => ReadId(req.Data),
                "UPDATE" => Update(req.Data),
                "DELETE" => Delete(req.Data),
                _ => new Response(false, "Nepoznata naredba")
            };
        }

        private Response Create(Character c)
        {
            _repo.Create(c);
            _logger.Insert(c);
            return new Response(true, "Uspjesno kreirano!");
        }

        private Response Update(Character c)
        {
            _repo.Update(c);
            _logger.Update(c);
            return new Response(true, "Uspjesno azurirano!");
        }

        private Response Delete(Character c)
        {
            _repo.Delete(c.Id);
            _logger.Delete(c.Id);
            return new Response(true, "Uspjesno obrisano!");
        }
        
        private Response ReadAll()
        {
            _repo.ReadAll();
            _logger.ReadAll();
            return new Response(true, "READ ALL izvrsen!");
        }

        private Response ReadId(Character c)
        {
            _repo.ReadById(c.Id);
            _logger.ReadId(c.Id);
            return new Response(true, "READ BY ID izvrsen!");
        }
    }
}
