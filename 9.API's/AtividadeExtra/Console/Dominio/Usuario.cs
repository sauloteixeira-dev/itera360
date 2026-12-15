// ============================================================================
//  MODELO do lado do Console.
//  É uma "cópia" simplificada da entidade da API, só para receber o JSON.
//  O nome das propriedades precisa bater com o JSON que a API devolve
//  (ex.: "nome" no JSON -> Nome aqui; maiúscula/minúscula não importa).
//
//  O Console NÃO acessa o banco. Ele só conversa com a API via HTTP.
// ============================================================================

namespace ConsumirApi.Dominio
{
    public class Usuario
    {
        public int Id { get; set; }        // "id": 1
        public string Nome { get; set; }   // "nome": "Saulo"
        public string Email { get; set; }  // "email": "saulo@email.com"
    }
}
