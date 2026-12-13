using System;
using System.Collections.Generic;
using System.Text;

namespace MovieCore.DTOs
{
    public class PagingParameters
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 10;
        private int _page = 1;


        public int Page
        {
            get => _page;
            //set => _page = value < 1 ? 1 : value;
            set
            {
                if(value < 1)
                {
                    _page = 1;
                }
                else
                {
                    _page = value;
                }
            }
        }

        public int PageSize
        {
            get => _pageSize;
            // One interesting way of writing:
            // set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 10 : value);
            set
            {
                if(value > MaxPageSize)
                {
                    _pageSize = MaxPageSize;
                }
                else if (value < 1)
                {
                    _pageSize = 10;
                }
                else
                {
                    _pageSize = value;
                }
            }
        }
    }
}
