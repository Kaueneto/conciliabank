using Google.Cloud.Firestore;


namespace conciliaUAU
{
    public class FirestoreService
    {
        private FirestoreDb db;

        public FirestoreService()
        {
            string projectId = Environment.GetEnvironmentVariable("FSTOREPID");


            db = FirestoreDb.Create(projectId);
        }

        public async Task<List<Pagamentosrecebidos>> BuscarBoletosPagosAsync()
        {
            CollectionReference colecao = db.Collection("boletos_pagos");

            QuerySnapshot snapshot = await colecao.GetSnapshotAsync();

            List<Pagamentosrecebidos> lista = new List<Pagamentosrecebidos>();

            foreach (DocumentSnapshot doc in snapshot.Documents)
            {
                lista.Add(doc.ConvertTo<Pagamentosrecebidos>());
            }

            return lista;
        }
    }
}