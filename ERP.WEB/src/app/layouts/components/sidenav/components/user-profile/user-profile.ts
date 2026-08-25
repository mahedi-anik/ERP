import {Component, CUSTOM_ELEMENTS_SCHEMA} from '@angular/core';
import {RouterLink} from '@angular/router';
import {NgbCollapseModule, NgbDropdown, NgbDropdownMenu, NgbDropdownToggle} from '@ng-bootstrap/ng-bootstrap';
import {NgIcon} from '@ng-icons/core';
import {userDropdownItems} from '@layouts/components/data';
import {AuthService} from '@core/services/auth.service';
import {NgIf} from '@angular/common';

@Component({
  selector: 'app-user-profile-sidenav',
  imports: [
    RouterLink,
    NgbCollapseModule,
    NgbDropdown,
    NgbDropdownToggle,
    NgbDropdownMenu,
    NgIcon,
    NgIf
  ],

  templateUrl: './user-profile.html',
  schemas: [CUSTOM_ELEMENTS_SCHEMA]
})
export class UserProfileSidenav {
  menuItems = userDropdownItems

  constructor(private authService: AuthService) {}

  logout() {
    this.authService.logout();
  }
}
