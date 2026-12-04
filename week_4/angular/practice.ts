// function FirstFactorial(num: number): number {
//     // Your code
//     var res : number = 1;
//     for(let i = num;i>=1;i--)
//         {
//             res = res*num;
//         } 

//     return res;
// }

import { Component } from '@angular/core';
import { UserService } from './user.service';

@Component({
  selector: 'app-users',
  standalone: true,
  template: `<h2>{{ userName }}</h2>`
})
export class UserComponent {

  userName = '';

  constructor(private userService: UserService) {
  }

  ngOnInit() {
    this.userService.getUserName().subscribe(name => {
      this.userName = name;
    });
  }
}