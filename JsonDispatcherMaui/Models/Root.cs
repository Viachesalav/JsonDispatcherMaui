/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
*/
namespace JsonDispatcherMaui.Models;

public sealed class Root<T>
{
    public List<T> Items { get; set; } = new();
}
