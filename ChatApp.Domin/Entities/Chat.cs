using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatApp.Domain.Entities
{
    public class Chat
    {
        public int Id { get; set; }
        public int UserAId {  get; set; }
        [ForeignKey("UserAId")]
        public User UserA { get; set; }
        public int UserBId { get; set; } //nave
        [ForeignKey("UserBId")]
        public User UserB { get; set; }
   
        public ICollection<Massage> Massages { get; set; } = new List<Massage>();
    }
}
