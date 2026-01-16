using Google.Cloud.Firestore;

namespace conciliaUAU
{
    [FirestoreData]
    public class Pagamentosrecebidos
    {
        [FirestoreProperty]
        public string idProcesso { get; set; }

        [FirestoreProperty]
        public string empresa { get; set; }

        [FirestoreProperty]
        public string statusBoleto { get; set; }

     
        [FirestoreProperty]
        public long VendaCliente { get; set; }

        [FirestoreProperty]
        public long ParcelaCliente { get; set; }

        [FirestoreProperty]
        public long idParcela { get; set; }

        [FirestoreProperty]
        public long codigoVenda { get; set; }


        [FirestoreProperty]
        public string valor { get; set; }

        [FirestoreProperty]
        public string valor_pago { get; set; }

        [FirestoreProperty]
        public string data_vencimento { get; set; }

        [FirestoreProperty]
        public string data_pagamento { get; set; }

        [FirestoreProperty]
        public string data_compensacao { get; set; }
    }
}
