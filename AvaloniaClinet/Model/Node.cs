using AvaloniaClinet.ViewModels;
using Google.Protobuf.WellKnownTypes;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.Model
{
    public class Node<T>
    {
        public ObservableCollection<Node<T>>? SubNodes { get; }


        public string Title { get; set; }
        

        public T Item { get; set; }

       public Node()
       {
         
       }


        public Node(string title, List<Node<T>> subNodes)
        {
            Title = title;
            SubNodes = SubNodes ?? new ObservableCollection<Node<T>>();
            SubNodes.AddRange(subNodes);
        }
    }
}
