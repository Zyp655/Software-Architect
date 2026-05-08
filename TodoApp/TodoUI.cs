using System;
using System.Collections.Generic;

namespace TodoApp
{
    public class TodoUI
    {
        private readonly TodoService _service;

        public TodoUI()
        {
            _service = new TodoService();
        }

        public void ShowTodos()
        {
            var todos = _service.GetAll();
            Console.WriteLine("=====DANH SÁCH CÔNG VI?C=====");

            foreach (var todo in todos)
            {
                Console.WriteLine(todo.ToString());
            }

            if (todos.Count <= 0)
            {
                Console.WriteLine("Ch?a có công vi?c!");
            }
        }
    }
}
