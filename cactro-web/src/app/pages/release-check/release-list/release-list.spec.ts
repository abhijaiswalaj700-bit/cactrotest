import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ReleaseList } from './release-list';

describe('ReleaseList', () => {
  let component: ReleaseList;
  let fixture: ComponentFixture<ReleaseList>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ReleaseList],
    }).compileComponents();

    fixture = TestBed.createComponent(ReleaseList);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
