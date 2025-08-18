import { Component, Input, OnInit } from '@angular/core';
import { CourseCategory } from '../../../models/category';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { TabsModule } from 'ngx-bootstrap/tabs';
import { CategoryService } from '../../../services/category.services';

@Component({
  selector: 'app-category',
  standalone: true,
  imports: [FormsModule, CommonModule, RouterModule, TabsModule],
  templateUrl: './category.component.html',
  styleUrl: './category.component.css',
})
export class CategoryComponent implements OnInit {
  @Input() categories: CourseCategory[] = [];
  @Input() viewType: 'tabs' | 'list' = 'list'; // Default to 'tabs'

  selectedCategory: CourseCategory | null = null;

  constructor(private categoryService:CategoryService) {}

  ngOnInit(): void {

    this.getCategories();
    // Default to the first category if viewType is 'tabs'
    if (this.viewType === 'tabs') {
      this.selectCategory(this.categories[0]);
    }
  }

  selectCategory(category: CourseCategory): void {
    this.selectedCategory = category;
  }

  getCategories(){
    this.categoryService.getCategories().subscribe(s=>{
      this.categories = s;
    });
  }
}