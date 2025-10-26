using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ChatApp.Domain.Entities
{
    public class Massage
    {
        public int Id { get; set; }
        public string MassageContant { get; set; }
        public DateTime MassageDate { get; set; }
        public bool IsReceived { get; set; }
        public int SenderId { get; set; }
        public int ReceiverId { get; set; }
        //nave
        [ForeignKey("SenderId")]
        public User? Sender { get; set; }

        [ForeignKey("ReceiverId")]
        public User? Receiver { get; set; }
        public int ChatId { get; set; }
        [JsonIgnore]
        public Chat? Chat { get; set; }
        
       
        
       
        
       
    }
}
