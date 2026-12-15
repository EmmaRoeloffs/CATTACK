import { createRouter, createWebHistory } from 'vue-router'
import HomeView from '@/views/HomeView.vue'

const emptyGameView = () => import('@/views/EmptyGameView.vue')

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', name: 'home', component: HomeView },
    { path: '/login', name: 'login', component: HomeView },
    {
      path: '/',
      component: () => import('@/layouts/GameLayout.vue'),
      beforeEnter: () => sessionStorage.getItem('catattack.token') ? true : { name: 'login' },
      children: [
        { path: 'tutorial', name: 'tutorial', redirect: { name: 'collection' } },
        { path: 'collection', name: 'collection', component: () => import('@/views/CollectionView.vue') },
        { path: 'leaderboard', name: 'leaderboard', component: emptyGameView },
        { path: 'battle', name: 'battle', component: emptyGameView },
        { path: 'shop', name: 'shop', component: emptyGameView },
        { path: 'collection/owned', name: 'owned', component: () => import('@/views/CollectionView.vue') },
        { path: 'collection/upgrade', name: 'upgrade', redirect: { name: 'owned' } },
        { path: 'collection/team', name: 'team', component: emptyGameView },
        { path: 'collection/skills', name: 'skills', component: emptyGameView },
        { path: 'settings', name: 'settings', component: emptyGameView },
        { path: 'discord', name: 'discord', component: emptyGameView },
      ],
    },
    { path: '/dashboard', name: 'dashboard', redirect: { name: 'collection' } },
  ],
})

export default router
