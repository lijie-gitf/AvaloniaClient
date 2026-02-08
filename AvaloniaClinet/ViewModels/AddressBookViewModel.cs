using Avalonia.Collections;
using AvaloniaClinet.Model;
using IM.Application.Dto;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaClinet.ViewModels
{
    public class AddressBookViewModel: ViewModelBase
    {


        /// <summary>
        /// 树形集合
        /// </summary>
        public ObservableCollection<Node<UserInfoDto>> Nodes { get; }

        /// <summary>
        /// 选中的节点
        /// </summary>
        private Node<UserInfoDto> _selectedNodes;
        public Node<UserInfoDto> SelectedNodes
        {
            get => _selectedNodes;
            set => this.RaiseAndSetIfChanged(ref _selectedNodes, value);
        }
        


        public AddressBookViewModel()
        {
            //伪代码，模拟联系人
            var subNodes=new List<Node<UserInfoDto>>();

           
            subNodes.Add(new Node<UserInfoDto>
            {
                Title="张三",
                Item=new UserInfoDto { 
                NickName="张三"
                }
            });
            subNodes.Add(new Node<UserInfoDto>
            {
                Title = "李四",
                Item = new UserInfoDto
                {
                    NickName = "李四"
                }
            });
            subNodes.Add(new Node<UserInfoDto>
            {
                Title = "王五",
                Item = new UserInfoDto
                {
                    NickName = "王五"
                }
            });
            Nodes = new ObservableCollection<Node<UserInfoDto>>
                        {
                              new Node<UserInfoDto>("联系人",subNodes)
                        };
        }
    }
}
