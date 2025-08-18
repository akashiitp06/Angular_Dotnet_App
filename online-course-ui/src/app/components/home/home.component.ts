import { Component } from '@angular/core';
import { PlansAndPricingComponent } from "../plans-and-pricing/plans-and-pricing.component";
import { CategoryComponent } from "../core/category/category.component";

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [PlansAndPricingComponent, CategoryComponent],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent {

}
