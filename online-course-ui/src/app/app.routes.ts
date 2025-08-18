import { Routes } from '@angular/router';
import { HomeComponent } from './components/home/home.component';
import { AboutUsComponent } from './components/core/about-us/about-us.component';
import { PlansAndPricingComponent } from './components/plans-and-pricing/plans-and-pricing.component';
import { PriceComponent } from './components/price/price.component';
import { ContactUsComponent } from './components/core/contact-us/contact-us.component';
import { CategoryComponent } from './components/core/category/category.component';
import { BrowseComponent } from './components/core/browse/browse.component';
import { CourseByCategoryComponent } from './components/core/course-by-category/course-by-category.component';
import { CourseDetailsComponent } from './components/core/course-details/course-details.component';
// import { courseResolver } from './components/core/course-details/course.resolver';

export const routes: Routes = [
  { path: '', component: HomeComponent }, // Default page
  { path: 'about-us', component: AboutUsComponent },
  { path: 'plans-and-pricing', component: PlansAndPricingComponent },
  { path: 'price', component: PriceComponent },
  {path: 'contact-us', component: ContactUsComponent },
  {path: 'category', component: CategoryComponent },
  {path: 'course/browse', component:BrowseComponent}, // Redirect to Category
  {path: 'course/category/:categoryId', component: CourseByCategoryComponent }, // Category-specifCourseByCategoryComponentic courses
  {
    path: 'course/session-details/:courseId',
    component: CourseDetailsComponent,
    // resolve : {
    //   courseDetails: courseResolver
    // }
  },
  { path: '**', redirectTo: '' } // Fallback to Home
];
 